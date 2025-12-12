# Quick Testing Guide - Ten4 Phone Forward System

## 🚀 Both Services Running!

### Backend API
- **URL:** https://localhost:7000
- **Swagger:** https://localhost:7000/swagger
- **Status:** ✅ Running

### Frontend UI
- **URL:** http://localhost:5173
- **Status:** ✅ Starting up...

---

## 🎯 Quick Test Workflow

### Full End-to-End Test (5 minutes)

#### Step 1: Open the Frontend
Open your browser to: **http://localhost:5173**

You should see the Ten4 Phone Forward Manager interface.

#### Step 2: Search for a Clinic
1. In the "Create Forward" tab
2. Type **"Main"** or **"ORG001"** in the search box
3. Click **Search**
4. You should see search results appear

#### Step 3: Select a Clinic
1. Click on **"Main Clinic - Downtown"**
2. The phone list will appear below

#### Step 4: Select a Phone
1. Click on one of the phone numbers (e.g., **555-0100**)
2. The forward details form will appear

#### Step 5: Create a Forward
1. **Destination Number:** Enter `555-9999`
2. **Unforward Date:** Pick tomorrow's date
3. **Unforward Time:** Pick a time (e.g., 17:00)
4. **Your Email/Name:** Enter your email
5. Click **"Create Forward"**
6. You should see a success message!

#### Step 6: View Active Forwards
1. Click the **"Active Forwards"** tab
2. You should see your newly created forward!
3. Try clicking **"Cancel Forward"** to remove it

---

## 📊 Available Mock Data

### Oracle Sites You Can Search For:

1. **ORG001** - Main Clinic - Downtown
   - 555-0100 (Main)
   - 555-0101 ext. 101 (Reception)
   - 555-0102 ext. 102 (Nurse Station)

2. **ORG002** - West Side Medical Center
   - 555-0200 (Main)
   - 555-0201 ext. 201 (Admin)

3. **ORG003** - East Valley Urgent Care
   - 555-0300 (Main)
   - 555-0301 ext. 301 (Triage)
   - 555-0302 ext. 302 (Fax)

### Search Terms That Work:
- "Main" → finds Main Clinic
- "West" → finds West Side
- "East" → finds East Valley
- "ORG" → finds all three
- "ORG001" → finds Main Clinic specifically
- "Urgent" → finds East Valley Urgent Care

---

## 🔧 Troubleshooting

### "Failed to load" or Network Errors

**Problem:** Frontend can't connect to backend

**Solution:**
1. Make sure backend is running at https://localhost:7000
2. Check if you have a certificate warning - click "Advanced" → "Proceed" in browser
3. If still failing, create `.env.local` file in the `frontend` folder with:
   ```
   VITE_API_BASE_URL=https://localhost:7000
   ```

### "Search failed" Message

**Problem:** API connection issue

**Quick Fix:**
1. Open a new browser tab to https://localhost:7000/swagger
2. If you see a security warning, accept it
3. Go back to the frontend and try again

### Nothing Happens When I Click

**Problem:** JavaScript error

**Check:**
1. Open browser DevTools (F12)
2. Look at the Console tab for errors
3. Check the Network tab to see if API calls are being made

---

## 🎨 UI Features

### Current Features:
- ✅ Two-tab interface (Create / View Active)
- ✅ Oracle search with live results
- ✅ Phone selection with forwarding status
- ✅ Date/time picker for scheduled unforward
- ✅ Active forwards list with details
- ✅ Cancel forward functionality
- ✅ Auto-refresh capability
- ✅ Success/error messages

### What Works:
- Search is case-insensitive and partial match
- You can search by Oracle number OR clinic name
- Phone numbers show if they're already forwarded
- Active forwards show all details including scheduled time
- Cancel immediately removes the forward

---

## 🧪 Testing Scenarios

### Scenario 1: Basic Forward
1. Search: "ORG001"
2. Select: Main Clinic
3. Pick: 555-0100
4. Forward to: 555-9999
5. Schedule: Tomorrow at 5 PM
6. ✅ Should succeed

### Scenario 2: Phone Already Forwarded
1. Create a forward (as above)
2. Try to forward the SAME phone again
3. ❌ Should show error: "Phone is already forwarded"

### Scenario 3: Multiple Forwards
1. Create forward for 555-0100
2. Create forward for 555-0101
3. Switch to "Active Forwards" tab
4. ✅ Should see both forwards listed

### Scenario 4: Cancel Forward
1. Create a forward
2. Go to Active Forwards tab
3. Click "Cancel Forward"
4. Confirm the prompt
5. ✅ Forward should disappear from list

---

## 📱 API Testing (Alternative)

If you prefer testing via Swagger instead of the UI:

### Swagger UI: https://localhost:7000/swagger

**Test Sequence:**
1. **OracleSearch → GET /api/oraclesearch** → Enter "Main"
2. **OracleSearch → GET /api/oraclesearch/{oracleNumber}/phones** → Enter "ORG001"
3. **PhoneForwards → POST /api/phoneforwards** → Use example JSON
4. **PhoneForwards → GET /api/phoneforwards** → See your created forward
5. **PhoneForwards → DELETE /api/phoneforwards/{id}** → Cancel it

---

## 🐛 Known Limitations (For Now)

### Current Implementation:
- ⚠️ **In-Memory Storage** - Data resets when API restarts
- ⚠️ **No Database** - Everything is temporary
- ⚠️ **No Auto-Unforward** - Hangfire not implemented yet
- ⚠️ **Mock API Only** - Not connected to real Ten4 system

### These are INTENTIONAL for testing:
- Mock data is hardcoded (3 clinics, 8 phones)
- Forwards don't actually remove at scheduled time (no Hangfire yet)
- No authentication (everyone can access everything)
- No audit logging shown in UI

---

## ✅ Success Criteria

You know everything is working when you can:
- ✅ Search and find clinics
- ✅ See phone lists for each clinic
- ✅ Create a forward successfully
- ✅ See it appear in Active Forwards
- ✅ Cancel a forward
- ✅ See it disappear from the list

---

## 🎯 Next Steps After Testing

Once you verify everything works:

1. **Database Setup** - Switch from in-memory to SQL Server
2. **Hangfire Integration** - Add automatic unforward scheduling
3. **Real Ten4 API** - Replace mock with actual API (when you get access)
4. **Authentication** - Add user login
5. **Notifications** - Email alerts for failures
6. **UI Polish** - Better styling and UX

---

## 📞 Quick Commands Reference

### Start Both Services:
```bash
# Terminal 1 - Backend
cd backend/PhoneForwardAPI
dotnet run

# Terminal 2 - Frontend  
cd frontend
npm run dev
```

### Stop Services:
- Press `Ctrl+C` in each terminal

### View Logs:
- **Backend:** Check the terminal where `dotnet run` is running
- **Frontend:** Browser DevTools → Console tab

---

**Happy Testing! 🚀**

Try breaking things! That's how we find issues early. 😄

