import { useState, useEffect } from 'react';
import { oracleApi, forwardsApi } from './services/api';
import type { OracleSearchResult, PhoneInfo, PhoneForwardResponse } from './types';

function App() {
  const [activeTab, setActiveTab] = useState<'create' | 'active'>('create');
  
  // Search state
  const [searchQuery, setSearchQuery] = useState('');
  const [searchResults, setSearchResults] = useState<OracleSearchResult[]>([]);
  const [selectedOracle, setSelectedOracle] = useState<OracleSearchResult | null>(null);
  const [selectedPhone, setSelectedPhone] = useState<PhoneInfo | null>(null);
  const [searching, setSearching] = useState(false);
  
  // Forward creation state
  const [destinationNumber, setDestinationNumber] = useState('');
  const [scheduledDate, setScheduledDate] = useState('');
  const [scheduledTime, setScheduledTime] = useState('');
  const [forwardedBy, setForwardedBy] = useState('');
  const [creating, setCreating] = useState(false);
  const [createMessage, setCreateMessage] = useState('');
  
  // Active forwards state
  const [activeForwards, setActiveForwards] = useState<PhoneForwardResponse[]>([]);
  const [loading, setLoading] = useState(false);

  // Load active forwards
  const loadActiveForwards = async () => {
    setLoading(true);
    try {
      const forwards = await forwardsApi.getActive();
      setActiveForwards(forwards);
    } catch (error) {
      console.error('Failed to load forwards:', error);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    if (activeTab === 'active') {
      loadActiveForwards();
    }
  }, [activeTab]);

  // Search for Oracles
  const handleSearch = async () => {
    if (!searchQuery.trim()) return;
    
    setSearching(true);
    try {
      const results = await oracleApi.search(searchQuery);
      setSearchResults(results);
      setSelectedOracle(null);
      setSelectedPhone(null);
    } catch (error) {
      console.error('Search failed:', error);
      alert('Search failed. Make sure the API is running at https://localhost:7000');
    } finally {
      setSearching(false);
    }
  };

  // Create forward
  const handleCreateForward = async () => {
    if (!selectedOracle || !selectedPhone || !destinationNumber || !scheduledDate || !scheduledTime || !forwardedBy) {
      alert('Please fill in all fields');
      return;
    }

    setCreating(true);
    setCreateMessage('');
    
    try {
      // Parse date/time components and treat as EST, then convert to UTC
      // NOTE: Hardcoded to EST for now. Future enhancement: per-clinic timezone support
      const [year, month, day] = scheduledDate.split('-').map(Number);
      const [hours, minutes] = scheduledTime.split(':').map(Number);
      
      // Create UTC date from components, then adjust for EST offset
      // EST is UTC-5, so to convert EST to UTC, we add 5 hours
      const estOffsetHours = 5;
      const utcHours = hours + estOffsetHours;
      
      const scheduledDateTime = new Date(Date.UTC(year, month - 1, day, utcHours, minutes, 0)).toISOString();
      
      await forwardsApi.create({
        oracleNumber: selectedOracle.oracleNumber,
        oracleName: selectedOracle.oracleName,
        phoneNumber: selectedPhone.phoneNumber,
        extension: selectedPhone.extension,
        destinationNumber,
        scheduledUnforwardAt: scheduledDateTime,
        forwardedBy,
      });

      setCreateMessage('✅ Forward created successfully!');
      
      // Reset form
      setTimeout(() => {
        setSelectedOracle(null);
        setSelectedPhone(null);
        setDestinationNumber('');
        setScheduledDate('');
        setScheduledTime('');
        setSearchResults([]);
        setSearchQuery('');
        setCreateMessage('');
      }, 2000);
    } catch (error: any) {
      console.error('Failed to create forward:', error);
      setCreateMessage(`❌ Failed: ${error.response?.data?.message || error.message}`);
    } finally {
      setCreating(false);
    }
  };

  // Cancel forward
  const handleCancelForward = async (id: number) => {
    if (!confirm('Are you sure you want to cancel this forward?')) return;
    
    try {
      await forwardsApi.cancel(id, forwardedBy || 'user');
      await loadActiveForwards();
    } catch (error) {
      console.error('Failed to cancel forward:', error);
      alert('Failed to cancel forward');
    }
  };

  return (
    <div className="min-h-screen bg-gray-100">
      {/* Header */}
      <div className="bg-white shadow">
        <div className="max-w-7xl mx-auto px-4 py-4">
          <h1 className="text-2xl font-bold text-gray-900">Ten4 Phone Forward Manager</h1>
          <p className="text-sm text-gray-600">Automate phone forwards with scheduled removal</p>
        </div>
      </div>

      {/* Tabs */}
      <div className="max-w-7xl mx-auto px-4 py-6">
        <div className="border-b border-gray-200 mb-6">
          <nav className="-mb-px flex space-x-8">
            <button
              onClick={() => setActiveTab('create')}
              className={`py-2 px-1 border-b-2 font-medium text-sm ${
                activeTab === 'create'
                  ? 'border-blue-500 text-blue-600'
                  : 'border-transparent text-gray-500 hover:text-gray-700 hover:border-gray-300'
              }`}
            >
              Create Forward
            </button>
            <button
              onClick={() => setActiveTab('active')}
              className={`py-2 px-1 border-b-2 font-medium text-sm ${
                activeTab === 'active'
                  ? 'border-blue-500 text-blue-600'
                  : 'border-transparent text-gray-500 hover:text-gray-700 hover:border-gray-300'
              }`}
            >
              Active Forwards {activeForwards.length > 0 && `(${activeForwards.length})`}
            </button>
          </nav>
        </div>

        {/* Create Forward Tab */}
        {activeTab === 'create' && (
          <div className="space-y-6">
            {/* Step 1: Search for Oracle */}
            <div className="bg-white p-6 rounded-lg shadow">
              <h2 className="text-lg font-semibold mb-4">Step 1: Search for Clinic</h2>
              <div className="flex gap-2">
                <input
                  type="text"
                  value={searchQuery}
                  onChange={(e) => setSearchQuery(e.target.value)}
                  onKeyDown={(e) => e.key === 'Enter' && handleSearch()}
                  placeholder="Enter Oracle number or clinic name..."
                  className="flex-1 px-4 py-2 border border-gray-300 rounded-md focus:ring-2 focus:ring-blue-500 focus:border-blue-500"
                />
                <button
                  onClick={handleSearch}
                  disabled={searching}
                  className="px-6 py-2 bg-blue-600 text-white rounded-md hover:bg-blue-700 disabled:bg-gray-400"
                >
                  {searching ? 'Searching...' : 'Search'}
                </button>
              </div>

              {/* Search Results */}
              {searchResults.length > 0 && (
                <div className="mt-4 space-y-2">
                  {searchResults.map((oracle) => (
                    <div
                      key={oracle.oracleNumber}
                      onClick={() => setSelectedOracle(oracle)}
                      className={`p-4 border rounded-md cursor-pointer transition ${
                        selectedOracle?.oracleNumber === oracle.oracleNumber
                          ? 'border-blue-500 bg-blue-50'
                          : 'border-gray-200 hover:border-gray-300'
                      }`}
                    >
                      <div className="font-medium">{oracle.oracleName}</div>
                      <div className="text-sm text-gray-600">{oracle.oracleNumber} • {oracle.location}</div>
                      <div className="text-sm text-gray-500 mt-1">{oracle.phones.length} phone(s) available</div>
                    </div>
                  ))}
                </div>
              )}
            </div>

            {/* Step 2: Select Phone */}
            {selectedOracle && (
              <div className="bg-white p-6 rounded-lg shadow">
                <h2 className="text-lg font-semibold mb-4">Step 2: Select Phone</h2>
                <div className="space-y-2">
                  {selectedOracle.phones.map((phone, idx) => (
                    <div
                      key={idx}
                      onClick={() => setSelectedPhone(phone)}
                      className={`p-4 border rounded-md cursor-pointer transition ${
                        selectedPhone?.phoneNumber === phone.phoneNumber
                          ? 'border-blue-500 bg-blue-50'
                          : 'border-gray-200 hover:border-gray-300'
                      } ${phone.isForwarded ? 'opacity-50' : ''}`}
                    >
                      <div className="flex justify-between items-center">
                        <div>
                          <div className="font-medium">
                            {phone.phoneNumber}
                            {phone.extension && ` ext. ${phone.extension}`}
                          </div>
                          <div className="text-sm text-gray-600">{phone.phoneType}</div>
                        </div>
                        {phone.isForwarded && (
                          <span className="text-sm text-orange-600">
                            Already forwarded to {phone.forwardedTo}
                          </span>
                        )}
                      </div>
                    </div>
                  ))}
                </div>
              </div>
            )}

            {/* Step 3: Forward Details */}
            {selectedPhone && (
              <div className="bg-white p-6 rounded-lg shadow">
                <h2 className="text-lg font-semibold mb-4">Step 3: Forward Details</h2>
                <div className="space-y-4">
                  <div>
                    <label className="block text-sm font-medium text-gray-700 mb-1">
                      Destination Phone Number *
                    </label>
                    <input
                      type="tel"
                      value={destinationNumber}
                      onChange={(e) => setDestinationNumber(e.target.value)}
                      placeholder="555-9999"
                      className="w-full px-4 py-2 border border-gray-300 rounded-md focus:ring-2 focus:ring-blue-500"
                    />
                  </div>

                  <div className="grid grid-cols-2 gap-4">
                    <div>
                      <label className="block text-sm font-medium text-gray-700 mb-1">
                        Unforward Date *
                      </label>
                      <input
                        type="date"
                        value={scheduledDate}
                        onChange={(e) => setScheduledDate(e.target.value)}
                        className="w-full px-4 py-2 border border-gray-300 rounded-md focus:ring-2 focus:ring-blue-500"
                      />
                    </div>
                    <div>
                      <label className="block text-sm font-medium text-gray-700 mb-1">
                        Unforward Time *
                      </label>
                      <input
                        type="time"
                        value={scheduledTime}
                        onChange={(e) => setScheduledTime(e.target.value)}
                        className="w-full px-4 py-2 border border-gray-300 rounded-md focus:ring-2 focus:ring-blue-500"
                      />
                    </div>
                  </div>

                  <div>
                    <label className="block text-sm font-medium text-gray-700 mb-1">
                      Your Email/Name *
                    </label>
                    <input
                      type="text"
                      value={forwardedBy}
                      onChange={(e) => setForwardedBy(e.target.value)}
                      placeholder="john.doe@company.com"
                      className="w-full px-4 py-2 border border-gray-300 rounded-md focus:ring-2 focus:ring-blue-500"
                    />
                  </div>

                  <button
                    onClick={handleCreateForward}
                    disabled={creating}
                    className="w-full px-6 py-3 bg-green-600 text-white rounded-md hover:bg-green-700 disabled:bg-gray-400 font-medium"
                  >
                    {creating ? 'Creating Forward...' : 'Create Forward'}
                  </button>

                  {createMessage && (
                    <div className={`p-4 rounded-md ${createMessage.startsWith('✅') ? 'bg-green-50 text-green-800' : 'bg-red-50 text-red-800'}`}>
                      {createMessage}
                    </div>
                  )}
                </div>
              </div>
            )}
          </div>
        )}

        {/* Active Forwards Tab */}
        {activeTab === 'active' && (
          <div className="bg-white rounded-lg shadow">
            <div className="p-6 border-b border-gray-200 flex justify-between items-center">
              <h2 className="text-lg font-semibold">Active Forwards</h2>
              <button
                onClick={loadActiveForwards}
                disabled={loading}
                className="px-4 py-2 text-sm bg-blue-600 text-white rounded-md hover:bg-blue-700 disabled:bg-gray-400"
              >
                {loading ? 'Refreshing...' : 'Refresh'}
              </button>
            </div>

            {loading ? (
              <div className="p-6 text-center text-gray-500">Loading...</div>
            ) : activeForwards.length === 0 ? (
              <div className="p-6 text-center text-gray-500">No active forwards</div>
            ) : (
              <div className="divide-y divide-gray-200">
                {activeForwards.map((forward) => (
                  <div key={forward.id} className="p-6">
                    <div className="flex justify-between items-start">
                      <div className="flex-1">
                        <div className="flex items-center gap-3 mb-2">
                          <h3 className="font-semibold text-lg">{forward.oracleName}</h3>
                          <span className="px-2 py-1 bg-green-100 text-green-800 text-xs rounded-full">
                            Active
                          </span>
                        </div>
                        <div className="grid grid-cols-2 gap-4 text-sm">
                          <div>
                            <span className="text-gray-600">From:</span>{' '}
                            <span className="font-medium">
                              {forward.phoneNumber}
                              {forward.extension && ` ext. ${forward.extension}`}
                            </span>
                          </div>
                          <div>
                            <span className="text-gray-600">To:</span>{' '}
                            <span className="font-medium">{forward.destinationNumber}</span>
                          </div>
                          <div>
                            <span className="text-gray-600">Created by:</span> {forward.forwardedBy}
                          </div>
                          <div>
                            <span className="text-gray-600">Scheduled removal:</span>{' '}
                            <span className="font-medium">
                              {new Date(forward.scheduledUnforwardAt).toLocaleString()}
                            </span>
                          </div>
                        </div>
                      </div>
                      <button
                        onClick={() => handleCancelForward(forward.id)}
                        className="px-4 py-2 text-sm bg-red-600 text-white rounded-md hover:bg-red-700"
                      >
                        Cancel Forward
                      </button>
                    </div>
                  </div>
                ))}
              </div>
            )}
          </div>
        )}
      </div>
    </div>
  );
}

export default App;
