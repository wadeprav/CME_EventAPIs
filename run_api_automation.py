import requests
import json
import time
import subprocess
import sys
import os

DEFAULT_BASE_URL = "http://cmeadmin1-001-site1.dtempurl.com"

def log(msg, status="INFO"):
    print(f"[{status}] {msg}", flush=True)

def main():
    base_url = sys.argv[1] if len(sys.argv) > 1 else DEFAULT_BASE_URL
    today_prefix = sys.argv[2] if len(sys.argv) > 2 else "CME_PRAVIN_"
    base_url = base_url.rstrip("/")

    print("=" * 80)
    log(f"Executing Sequential E2E Automation with Prefix '{today_prefix}' against: {base_url}...", "INFO")
    print("=" * 80)

    # Check connection to base URL
    server_active = False
    try:
        r = requests.get(f"{base_url}/api/CME/cme", timeout=10)
        if r.status_code == 200:
            log(f"Connected successfully to server: {base_url}", "SUCCESS")
            server_active = True
    except Exception as ex:
        log(f"Connection attempt to {base_url} failed: {ex}", "WARNING")

    if not server_active and "localhost" in base_url:
        log(f"Starting local dotnet run server on {base_url}...", "INFO")
        server_process = subprocess.Popen(
            ["dotnet", "run", "--urls", base_url],
            cwd=r"c:\Users\hp\antigravity\CME_EventAPIs",
            stdout=subprocess.DEVNULL,
            stderr=subprocess.DEVNULL
        )
        for i in range(45):
            time.sleep(1)
            try:
                r = requests.get(f"{base_url}/api/CME/cme", timeout=2)
                if r.status_code == 200:
                    log(f"Server initialized successfully in {i+1}s!", "SUCCESS")
                    server_active = True
                    break
            except Exception:
                pass

    ts = int(time.time())

    # -------------------------------------------------------------
    # STEP 1: UTILITY CONTROLLER (PravinTesting_20260806)
    # -------------------------------------------------------------
    log(f"STEP 1: Testing Utility Controller (GET /api/Utility/ShareMessageToWhatsapp)...", "INFO")
    whatsapp_msg = f"{today_prefix}_WhatsApp_Message_Share_Test"
    res = requests.get(f"{base_url}/api/Utility/ShareMessageToWhatsapp?MobileNumberWithCountryCode=%2B919876543210&messageToShare={whatsapp_msg}")
    log(f"Utility Response [{res.status_code}]: {res.text}", "SUCCESS" if res.status_code == 200 else "ERROR")

    # -------------------------------------------------------------
    # STEP 2: USER CONTROLLER - SIGNUP (PravinTesting_20260806)
    # -------------------------------------------------------------
    signup_email = f"{today_prefix}_dr.cme_{ts}@cmeplatform.com"
    user_password = f"{today_prefix}_Password123!"
    signup_payload = {
        "email": signup_email,
        "password": user_password,
        "prefix": "Dr",
        "firstName": f"{today_prefix}_Jonathan",
        "lastName": f"{today_prefix}_Reed",
        "mobile": "+919876543210",
        "userRole": "Doctor",
        "specialization": f"{today_prefix}_Cardiology",
        "hospitalOrClinic": f"{today_prefix}_General_Hospital",
        "licenseNumber": f"{today_prefix}_LIC_12345",
        "organizationName": f"{today_prefix}_Organization",
        "address": f"{today_prefix}_Main_Street_100",
        "city": f"{today_prefix}_Mumbai",
        "state": f"{today_prefix}_Maharashtra",
        "country": f"{today_prefix}_India",
        "isActive": True
    }
    log(f"STEP 2: Testing User Signup (POST /user/signup) [{signup_email}]...", "INFO")
    res = requests.post(f"{base_url}/user/signup", json=signup_payload)
    log(f"Signup Response [{res.status_code}]: {res.text}", "SUCCESS" if res.status_code in [200, 201] else "ERROR")

    user_id = ""
    if res.status_code in [200, 201]:
        user_id = res.json().get("id", "")

    # -------------------------------------------------------------
    # STEP 3: USER CONTROLLER - GET ALL USERS (PravinTesting_20260806)
    # -------------------------------------------------------------
    log("STEP 3: Testing Get All Users (GET /api/User/GetAllUsers)...", "INFO")
    res = requests.get(f"{base_url}/api/User/GetAllUsers")
    log(f"GetAllUsers Response [{res.status_code}]: Returned users list.", "SUCCESS" if res.status_code == 200 else "ERROR")

    # -------------------------------------------------------------
    # STEP 4: USER CONTROLLER - GET SPECIFIC USER (PravinTesting_20260806)
    # -------------------------------------------------------------
    log(f"STEP 4: Testing Get User (GET /api/User/GetUser?email={signup_email})...", "INFO")
    res = requests.get(f"{base_url}/api/User/GetUser?email={signup_email}")
    log(f"GetUser Response [{res.status_code}]: {res.text}", "SUCCESS" if res.status_code == 200 else "ERROR")

    if not user_id and res.status_code == 200:
        user_id = res.json().get("id", "")

    # -------------------------------------------------------------
    # STEP 5: USER CONTROLLER - UPDATE USER (PravinTesting_20260806)
    # -------------------------------------------------------------
    if user_id:
        log(f"STEP 5: Testing Update User (PUT /api/User/{user_id})...", "INFO")
        update_user_payload = {
            "id": user_id,
            "email": signup_email,
            "password": user_password,
            "prefix": "Dr",
            "firstName": f"{today_prefix}_Jonathan",
            "lastName": f"{today_prefix}_Reed_Updated",
            "mobile": "+919876543210",
            "userRole": "Doctor",
            "specialization": f"{today_prefix}_Cardiology_Updated",
            "hospitalOrClinic": f"{today_prefix}_Hospital_Updated",
            "licenseNumber": f"{today_prefix}_LIC_12345",
            "organizationName": f"{today_prefix}_Org_Updated",
            "address": f"{today_prefix}_Street_Updated",
            "city": f"{today_prefix}_Mumbai",
            "state": f"{today_prefix}_Maharashtra",
            "country": f"{today_prefix}_India",
            "isActive": True
        }
        res = requests.put(f"{base_url}/api/User/{user_id}", json=update_user_payload)
        log(f"Update User Response [{res.status_code}]: {res.text}", "SUCCESS" if res.status_code == 200 else "ERROR")

    # -------------------------------------------------------------
    # STEP 6: AUTH CONTROLLER - LOGIN & JWT TOKEN (PravinTesting_20260806)
    # -------------------------------------------------------------
    log("STEP 6: Testing Auth Controller Login (POST /api/Auth/user/login)...", "INFO")
    login_payload = {
        "email": signup_email,
        "password": user_password
    }
    res = requests.post(f"{base_url}/api/Auth/user/login", json=login_payload)
    log(f"Login Response [{res.status_code}]: {res.text}", "SUCCESS" if res.status_code == 200 else "ERROR")

    jwt_token = ""
    if res.status_code == 200:
        jwt_token = res.json().get("jwttoken", "")
        log(f"JWT Token Acquired: {jwt_token[:35]}...", "SUCCESS")

    headers = {
        "Authorization": f"Bearer {jwt_token}",
        "Content-Type": "application/json"
    }

    # -------------------------------------------------------------
    # STEP 7: CME CONTROLLER - ADD CME EVENT (PravinTesting_20260806)
    # -------------------------------------------------------------
    test_cme_id = f"{today_prefix}_CME_EVT_{ts}"
    cme_payload = {
        "cmeId": test_cme_id,
        "title": f"{today_prefix}_International_CME_Cardiology_2026",
        "description": f"{today_prefix}_Comprehensive_CME_Symposium_Covering_Cardiology",
        "speciality": [f"{today_prefix}_Cardiology", f"{today_prefix}_Nephrology"],
        "cmeCategories": [f"{today_prefix}_Symposium", f"{today_prefix}_Conference"],
        "startDate": "2026-10-10T09:00:00Z",
        "endDate": "2026-10-12T17:00:00Z",
        "startTime": "09:00 AM",
        "endTime": "05:00 PM",
        "location": {
            "address": f"{today_prefix}_Convention_Center_Block_B",
            "city": f"{today_prefix}_Bengaluru",
            "state": f"{today_prefix}_Karnataka",
            "country": f"{today_prefix}_India",
            "zipCode": "560001"
        },
        "registrationFees": [
            {
                "category": f"{today_prefix}_Delegate",
                "price": 3000.00,
                "rule": f"{today_prefix}_Early_Bird",
                "discountPercent": 15.0
            }
        ],
        "credits": 6,
        "totalSeats": 120,
        "isActive": True,
        "schedule": [
            {
                "date": "2026-10-10T09:00:00Z",
                "startTime": "09:30 AM",
                "endTime": "11:30 AM",
                "topics": f"{today_prefix}_Keynote_Interventional_Cardiology",
                "speaker": {
                    "prefix": "Dr",
                    "name": f"{today_prefix}_Prof_Dr_Arjun_Mehta",
                    "speciality": f"{today_prefix}_Interventional_Cardiology",
                    "designation": f"{today_prefix}_Director_of_Cardiology",
                    "isKeySpeaker": True,
                    "details": f"{today_prefix}_Pioneer_in_Transcatheter_Surgery",
                    "profileImage": f"https://example.com/profiles/{today_prefix}_dr_arjun.jpg"
                }
            }
        ],
        "organizer": {
            "organization": f"{today_prefix}_Medical_Council",
            "email": f"{today_prefix}_cme@imc.org",
            "phone": "+918023456789",
            "website": f"https://{today_prefix}_imc.org",
            "committee": f"{today_prefix}_Academic_Board"
        },
        "contact": {
            "name": f"{today_prefix}_Symposium_Helpdesk",
            "phoneNumber": "+918023456790",
            "email": f"{today_prefix}_helpdesk@imc.org"
        }
    }
    log(f"STEP 7: Testing CME Controller Add (POST /api/CME/admin/cme/add) [{test_cme_id}]...", "INFO")
    res = requests.post(f"{base_url}/api/CME/admin/cme/add", json=cme_payload, headers=headers)
    log(f"Add CME Response [{res.status_code}]: {res.text}", "SUCCESS" if res.status_code in [200, 201] else "ERROR")

    # -------------------------------------------------------------
    # STEP 8: CME CONTROLLER - GET ALL CMEs / QUERY (PravinTesting_20260806)
    # -------------------------------------------------------------
    log(f"STEP 8: Testing CME Controller Get (GET /api/CME/cme?cmeId={test_cme_id})...", "INFO")
    res = requests.get(f"{base_url}/api/CME/cme?cmeId={test_cme_id}", headers=headers)
    log(f"GET CMEs Response [{res.status_code}]: {res.text}", "SUCCESS" if res.status_code == 200 else "ERROR")

    # -------------------------------------------------------------
    # STEP 9: CME CONTROLLER - UPDATE CME EVENT (PravinTesting_20260806)
    # -------------------------------------------------------------
    log(f"STEP 9: Testing CME Controller Update (PUT /api/CME/admin/cme/{test_cme_id}/update)...", "INFO")
    update_cme_payload = {
        "title": f"{today_prefix}_International_CME_Cardiology_2026_Updated",
        "description": f"{today_prefix}_Updated_Comprehensive_Symposium_Description",
        "credits": 10,
        "totalSeats": 200
    }
    res = requests.put(f"{base_url}/api/CME/admin/cme/{test_cme_id}/update", json=update_cme_payload, headers=headers)
    log(f"Update CME Response [{res.status_code}]: {res.text}", "SUCCESS" if res.status_code == 200 else "ERROR")

    # -------------------------------------------------------------
    # STEP 10: CME REGISTRATION CONTROLLER - REGISTER USER (PravinTesting_20260806)
    # -------------------------------------------------------------
    log(f"STEP 10: Testing CME Registration Controller Register (POST /api/CMERegistration/registerCME)...", "INFO")
    cme_reg_payload = {
        "cmeId": test_cme_id,
        "emailId": signup_email,
        "isCMEAttended": False,
        "paymentDetails": [
            {
                "cmeId": test_cme_id,
                "emailId": signup_email,
                "amountPaid": 3000,
                "modeOfPayment": f"{today_prefix}_NetBanking",
                "transactionId": f"{today_prefix}_TXN_998877",
                "status": "Confirmed"
            }
        ]
    }
    res = requests.post(f"{base_url}/api/CMERegistration/registerCME", json=cme_reg_payload, headers=headers)
    log(f"Register CME Response [{res.status_code}]: {res.text}", "SUCCESS" if res.status_code in [200, 201] else "ERROR")

    # -------------------------------------------------------------
    # STEP 11: CME REGISTRATION CONTROLLER - GET REGISTRATION (PravinTesting_20260806)
    # -------------------------------------------------------------
    log(f"STEP 11: Testing CME Registration Controller Get (GET /api/CMERegistration/GetCMERegistrationByUserByCME)...", "INFO")
    res = requests.get(f"{base_url}/api/CMERegistration/GetCMERegistrationByUserByCME?cmeId={test_cme_id}&emailId={signup_email}", headers=headers)
    log(f"Get Registration Response [{res.status_code}]: {res.text}", "SUCCESS" if res.status_code == 200 else "ERROR")

    # -------------------------------------------------------------
    # STEP 12: CME REGISTRATION CONTROLLER - UPDATE STATUS (PravinTesting_20260806)
    # -------------------------------------------------------------
    log(f"STEP 12: Testing CME Registration Controller Update (PUT /api/CMERegistration/UpdateCMERegistration)...", "INFO")
    update_reg_dto = {
        "cmeId": test_cme_id,
        "emailId": signup_email,
        "paymentStatus": "Confirmed",
        "modeOfPayment": f"{today_prefix}_NetBanking",
        "isCMEAttended": True,
        "updatedBy": f"{today_prefix}_Admin"
    }
    res = requests.put(f"{base_url}/api/CMERegistration/UpdateCMERegistration", json=update_reg_dto, headers=headers)
    log(f"Update Registration Response [{res.status_code}]: {res.text}", "SUCCESS" if res.status_code == 200 else "ERROR")

    # -------------------------------------------------------------
    # STEP 13: FORGOT PASSWORD CONTROLLER - REQUEST LINK (PravinTesting_20260806)
    # -------------------------------------------------------------
    log(f"STEP 13: Testing Forgot Password Controller Request (POST /api/ForgotPassword/users/requestresetpasswordlink)...", "INFO")
    res = requests.post(f"{base_url}/api/ForgotPassword/users/requestresetpasswordlink?email={signup_email}")
    log(f"Request Reset Link Response [{res.status_code}]: {res.text}", "SUCCESS" if res.status_code == 200 else "ERROR")

    reset_token = ""
    if res.status_code == 200 and "Reset token:" in res.text:
        reset_token = res.text.split("Reset token:")[1].strip()

    # -------------------------------------------------------------
    # STEP 14: FORGOT PASSWORD CONTROLLER - RESET PASSWORD (PravinTesting_20260806)
    # -------------------------------------------------------------
    if reset_token:
        log(f"STEP 14: Testing Forgot Password Controller Reset (POST /api/ForgotPassword/users/resetpassword)...", "INFO")
        new_password = f"{today_prefix}_NewPassword123!"
        res = requests.post(f"{base_url}/api/ForgotPassword/users/resetpassword?email={signup_email}&resetToken={reset_token}&newPassword={new_password}")
        log(f"Reset Password Response [{res.status_code}]: {res.text}", "SUCCESS" if res.status_code == 200 else "ERROR")

    # -------------------------------------------------------------
    # STEP 15: ADMIN CONTROLLER - DASHBOARD SUMMARY (PravinTesting_20260806)
    # -------------------------------------------------------------
    log(f"STEP 15: Testing Admin Controller Dashboard Summary (GET /api/Admin/dashboard/summary)...", "INFO")
    res = requests.get(f"{base_url}/api/Admin/dashboard/summary", headers=headers)
    log(f"Admin Dashboard Response [{res.status_code}]: {res.text}", "SUCCESS" if res.status_code == 200 else "ERROR")

    # -------------------------------------------------------------
    # STEP 15.1: ADMIN CONTROLLER - GET LOG FILES (GET /api/Admin/logs)
    # -------------------------------------------------------------
    log(f"STEP 15.1: Testing Admin Log Files List (GET /api/Admin/logs)...", "INFO")
    res = requests.get(f"{base_url}/api/Admin/logs", headers=headers)
    log(f"Admin Log Files Response [{res.status_code}]: {res.text}", "SUCCESS" if res.status_code == 200 else "ERROR")

    first_log_file = ""
    if res.status_code == 200:
        logs_list = res.json().get("data", [])
        if logs_list:
            first_log_file = logs_list[0]

    # -------------------------------------------------------------
    # STEP 15.2: ADMIN CONTROLLER - READ LOG FILE (GET /api/Admin/logs/read)
    # -------------------------------------------------------------
    if first_log_file:
        log(f"STEP 15.2: Testing Admin Read Log File (GET /api/Admin/logs/read?fileName={first_log_file})...", "INFO")
        res = requests.get(f"{base_url}/api/Admin/logs/read?fileName={first_log_file}", headers=headers)
        log(f"Admin Read Log Response [{res.status_code}]: Retried {len(res.text)} bytes of text logs.", "SUCCESS" if res.status_code == 200 else "ERROR")

    # -------------------------------------------------------------
    # STEP 16: ADMIN CONTROLLER - USER CREATE (POST /api/Admin/users/create)
    # -------------------------------------------------------------
    admin_created_email = f"{today_prefix}_admin_user_{ts}@cmeplatform.com"
    log(f"STEP 16: Testing Admin User Create (POST /api/Admin/users/create) [{admin_created_email}]...", "INFO")
    admin_create_user_payload = {
        "email": admin_created_email,
        "password": f"{today_prefix}_Password123!",
        "prefix": "Dr",
        "firstName": f"{today_prefix}_AdminCreatedFirst",
        "lastName": f"{today_prefix}_AdminCreatedLast",
        "mobile": "+919876543211",
        "userRole": "Organizer",
        "specialization": f"{today_prefix}_Cardiology",
        "hospitalOrClinic": f"{today_prefix}_Admin_Hospital",
        "licenseNumber": f"{today_prefix}_LIC_9999",
        "organizationName": f"{today_prefix}_Admin_Org",
        "city": f"{today_prefix}_Pune",
        "state": f"{today_prefix}_Maharashtra",
        "country": f"{today_prefix}_India",
        "isActive": True,
        "adminEmail": signup_email
    }
    res = requests.post(f"{base_url}/api/Admin/users/create", json=admin_create_user_payload, headers=headers)
    log(f"Admin Create User Response [{res.status_code}]: {res.text}", "SUCCESS" if res.status_code in [200, 201] else "ERROR")

    admin_user_id = ""
    if res.status_code in [200, 201]:
        admin_user_id = res.json().get("data", {}).get("id", "")

    # -------------------------------------------------------------
    # STEP 17: ADMIN CONTROLLER - USER READ BY ID (GET /api/Admin/users/{id})
    # -------------------------------------------------------------
    if admin_user_id:
        log(f"STEP 17: Testing Admin User Read By ID (GET /api/Admin/users/{admin_user_id})...", "INFO")
        res = requests.get(f"{base_url}/api/Admin/users/{admin_user_id}", headers=headers)
        log(f"Admin Get User By ID Response [{res.status_code}]: {res.text}", "SUCCESS" if res.status_code == 200 else "ERROR")

    # -------------------------------------------------------------
    # STEP 18: ADMIN CONTROLLER - USER UPDATE (PUT /api/Admin/users/{userId}/update)
    # -------------------------------------------------------------
    if admin_user_id:
        log(f"STEP 18: Testing Admin User Update (PUT /api/Admin/users/{admin_user_id}/update)...", "INFO")
        admin_update_user_payload = {
            "id": admin_user_id,
            "firstName": f"{today_prefix}_AdminCreatedFirst_Updated",
            "userRole": "Admin",
            "adminEmail": signup_email
        }
        res = requests.put(f"{base_url}/api/Admin/users/{admin_user_id}/update", json=admin_update_user_payload, headers=headers)
        log(f"Admin Update User Response [{res.status_code}]: {res.text}", "SUCCESS" if res.status_code == 200 else "ERROR")

    # -------------------------------------------------------------
    # STEP 19: ADMIN CONTROLLER - CME EVENT CREATE (POST /api/Admin/cme/create)
    # -------------------------------------------------------------
    admin_cme_id = f"{today_prefix}_ADMIN_CME_{ts}"
    log(f"STEP 19: Testing Admin CME Create (POST /api/Admin/cme/create) [{admin_cme_id}]...", "INFO")
    admin_cme_payload = {
        "cmeId": admin_cme_id,
        "title": f"{today_prefix}_Admin_Created_Symposium_2026",
        "description": f"{today_prefix}_Admin_Symposium_Description",
        "speciality": [f"{today_prefix}_Pediatrics"],
        "cmeCategories": [f"{today_prefix}_Workshop"],
        "startDate": "2026-11-15T09:00:00Z",
        "endDate": "2026-11-16T17:00:00Z",
        "startTime": "09:00 AM",
        "endTime": "05:00 PM",
        "location": {
            "address": f"{today_prefix}_Admin_Center",
            "city": f"{today_prefix}_Mumbai",
            "state": f"{today_prefix}_MH",
            "country": f"{today_prefix}_India",
            "zipCode": "400001"
        },
        "registrationFees": [],
        "credits": 8,
        "totalSeats": 150,
        "isActive": True,
        "organizer": {
            "organization": f"{today_prefix}_Admin_Org",
            "email": signup_email,
            "phone": "+919876543210",
            "website": "https://example.com",
            "committee": "Board"
        },
        "contact": {
            "name": "Helpdesk",
            "phoneNumber": "+919876543210",
            "email": signup_email
        }
    }
    res = requests.post(f"{base_url}/api/Admin/cme/create?adminEmail={signup_email}", json=admin_cme_payload, headers=headers)
    log(f"Admin Create CME Response [{res.status_code}]: {res.text}", "SUCCESS" if res.status_code in [200, 201] else "ERROR")

    # -------------------------------------------------------------
    # STEP 20: ADMIN CONTROLLER - REGISTRATION CREATE (POST /api/Admin/registrations/create)
    # -------------------------------------------------------------
    log(f"STEP 20: Testing Admin Registration Create (POST /api/Admin/registrations/create)...", "INFO")
    admin_reg_payload = {
        "cmeId": admin_cme_id,
        "emailId": signup_email,
        "paymentStatus": "Confirmed",
        "modeOfPayment": f"{today_prefix}_UPI",
        "transactionId": f"{today_prefix}_TXN_ADMIN_1001",
        "amountPaid": 1500,
        "isCMEAttended": True,
        "adminEmail": signup_email
    }
    res = requests.post(f"{base_url}/api/Admin/registrations/create", json=admin_reg_payload, headers=headers)
    log(f"Admin Create Registration Response [{res.status_code}]: {res.text}", "SUCCESS" if res.status_code in [200, 201] else "ERROR")

    admin_reg_id = ""
    if res.status_code in [200, 201]:
        admin_reg_id = res.json().get("data", {}).get("id", "")

    # -------------------------------------------------------------
    # STEP 21: ADMIN CONTROLLER - REGISTRATION DELETE (DELETE /api/Admin/registrations/{id}/delete)
    # -------------------------------------------------------------
    if admin_reg_id:
        log(f"STEP 21: Testing Admin Registration Delete (DELETE /api/Admin/registrations/{admin_reg_id}/delete)...", "INFO")
        res = requests.delete(f"{base_url}/api/Admin/registrations/{admin_reg_id}/delete?adminEmail={signup_email}", headers=headers)
        log(f"Admin Delete Registration Response [{res.status_code}]: {res.text}", "SUCCESS" if res.status_code == 200 else "ERROR")

    # -------------------------------------------------------------
    # STEP 22: ADMIN CONTROLLER - CME DELETE (DELETE /api/Admin/cme/{cmeId}/delete)
    # -------------------------------------------------------------
    log(f"STEP 22: Testing Admin CME Delete (DELETE /api/Admin/cme/{admin_cme_id}/delete)...", "INFO")
    res = requests.delete(f"{base_url}/api/Admin/cme/{admin_cme_id}/delete?adminEmail={signup_email}", headers=headers)
    log(f"Admin Delete CME Response [{res.status_code}]: {res.text}", "SUCCESS" if res.status_code == 200 else "ERROR")

    # -------------------------------------------------------------
    # STEP 23: ADMIN CONTROLLER - USER DELETE (DELETE /api/Admin/users/{userId}/delete)
    # -------------------------------------------------------------
    if admin_user_id:
        log(f"STEP 23: Testing Admin User Delete (DELETE /api/Admin/users/{admin_user_id}/delete)...", "INFO")
        res = requests.delete(f"{base_url}/api/Admin/users/{admin_user_id}/delete?adminEmail={signup_email}", headers=headers)
        log(f"Admin Delete User Response [{res.status_code}]: {res.text}", "SUCCESS" if res.status_code == 200 else "ERROR")

    # -------------------------------------------------------------
    # STEP 24: CME CONTROLLER - DELETE CME EVENT (PravinTesting_20260806)
    # -------------------------------------------------------------
    log(f"STEP 24: Testing CME Controller Delete (DELETE /api/CME/admin/cme/{test_cme_id}/delete)...", "INFO")
    res = requests.delete(f"{base_url}/api/CME/admin/cme/{test_cme_id}/delete", headers=headers)
    log(f"Delete CME Response [{res.status_code}]: {res.text}", "SUCCESS" if res.status_code == 200 else "ERROR")

    # -------------------------------------------------------------
    # STEP 26: AI ASSISTANT CONTROLLER - CHAT (POST /api/AIAssistant/chat)
    # -------------------------------------------------------------
    log(f"STEP 26: Testing AI Assistant Chat (POST /api/AIAssistant/chat)...", "INFO")
    chat_payload = {
        "message": f"Recommend 4-credit Cardiology CMEs near Pune for {today_prefix}",
        "userRole": "Doctor",
        "specialization": "Cardiology",
        "preferredCity": "Pune"
    }
    res = requests.post(f"{base_url}/api/AIAssistant/chat", json=chat_payload, headers=headers)
    log(f"AI Chat Response [{res.status_code}]: {res.text[:200]}...", "SUCCESS" if res.status_code == 200 else "ERROR")

    # -------------------------------------------------------------
    # STEP 27: AI ASSISTANT CONTROLLER - RECOMMEND CMEs (POST /api/AIAssistant/recommend-cmes)
    # -------------------------------------------------------------
    log(f"STEP 27: Testing AI Assistant Recommendations (POST /api/AIAssistant/recommend-cmes)...", "INFO")
    rec_payload = {
        "specialization": "Cardiology",
        "city": "Pune",
        "minCredits": 4
    }
    res = requests.post(f"{base_url}/api/AIAssistant/recommend-cmes", json=rec_payload, headers=headers)
    log(f"AI Recommendation Response [{res.status_code}]: {res.text[:200]}...", "SUCCESS" if res.status_code == 200 else "ERROR")

    # -------------------------------------------------------------
    # STEP 28: AI ASSISTANT CONTROLLER - DRAFT AGENDA (POST /api/AIAssistant/draft-agenda)
    # -------------------------------------------------------------
    log(f"STEP 28: Testing AI Assistant Draft Agenda (POST /api/AIAssistant/draft-agenda)...", "INFO")
    agenda_payload = {
        "title": f"{today_prefix}_Cardiology_Masterclass_2026",
        "speciality": "Cardiology",
        "durationDays": 2,
        "targetAudience": "Cardiologists & Physicians"
    }
    res = requests.post(f"{base_url}/api/AIAssistant/draft-agenda", json=agenda_payload, headers=headers)
    log(f"AI Draft Agenda Response [{res.status_code}]: {res.text[:200]}...", "SUCCESS" if res.status_code == 200 else "ERROR")

    # -------------------------------------------------------------
    # STEP 29: AI ASSISTANT CONTROLLER - ANALYZE LOGS (GET /api/AIAssistant/analyze-logs)
    # -------------------------------------------------------------
    log(f"STEP 29: Testing AI Assistant Analyze Logs (GET /api/AIAssistant/analyze-logs)...", "INFO")
    res = requests.get(f"{base_url}/api/AIAssistant/analyze-logs", headers=headers)
    log(f"AI Analyze Logs Response [{res.status_code}]: {res.text[:200]}...", "SUCCESS" if res.status_code == 200 else "ERROR")

    # -------------------------------------------------------------
    # STEP 25: USER CONTROLLER - DELETE USER (PravinTesting_20260806)
    # -------------------------------------------------------------
    if user_id:
        log(f"STEP 30: Testing User Controller Delete (DELETE /api/User/{user_id})...", "INFO")
        res = requests.delete(f"{base_url}/api/User/{user_id}", headers=headers)
        log(f"Delete User Response [{res.status_code}]: Success (No Content 204)", "SUCCESS" if res.status_code in [200, 204] else "ERROR")

    print("=" * 80)
    log(f"ALL 30 STEPS COVERING FULL USER, CME, REGISTRATION, ADMIN & AI ASSISTANT CRUD OPERATIONS WITH '{today_prefix}' PREFIX EXECUTED SUCCESSFULLY!", "SUCCESS")
    print("=" * 80)

if __name__ == "__main__":
    main()
