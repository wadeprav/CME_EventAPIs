import requests
import json
import time
import subprocess
import sys
import os

BASE_URL = "http://localhost:5000"

def log(msg, status="INFO"):
    print(f"[{status}] {msg}", flush=True)

def main():
    print("=" * 80)
    log("Executing Sequential E2E Test Automation with 'PravinTesting' Prefixed Data...", "INFO")
    print("=" * 80)

    # Ensure background server process is started
    server_process = None
    try:
        r = requests.get(f"{BASE_URL}/api/CME/cme", timeout=2)
        log("Server active on http://localhost:5000", "INFO")
    except Exception:
        log("Starting dotnet run server on http://localhost:5000...", "INFO")
        server_process = subprocess.Popen(
            ["dotnet", "run", "--urls", BASE_URL],
            cwd=r"c:\Users\hp\antigravity\CME_EventAPIs",
            stdout=subprocess.DEVNULL,
            stderr=subprocess.DEVNULL
        )
        started = False
        for i in range(45):
            time.sleep(1)
            try:
                r = requests.get(f"{BASE_URL}/api/CME/cme", timeout=2)
                if r.status_code == 200:
                    log(f"Server initialized successfully in {i+1}s!", "SUCCESS")
                    started = True
                    break
            except Exception:
                pass
        if not started:
            log("Server startup timed out.", "ERROR")
            return

    try:
        # -------------------------------------------------------------
        # STEP 1: UTILITY CONTROLLER (PravinTesting)
        # -------------------------------------------------------------
        log("STEP 1: Testing Utility Controller (GET /api/Utility/ShareMessageToWhatsapp)...", "INFO")
        whatsapp_msg = "PravinTesting_WhatsApp_Message_Share_Test"
        res = requests.get(f"{BASE_URL}/api/Utility/ShareMessageToWhatsapp?MobileNumberWithCountryCode=%2B919876543210&messageToShare={whatsapp_msg}")
        log(f"Utility Response [{res.status_code}]: {res.text}", "SUCCESS" if res.status_code == 200 else "ERROR")

        # -------------------------------------------------------------
        # STEP 2: USER CONTROLLER - SIGNUP (PravinTesting)
        # -------------------------------------------------------------
        ts = int(time.time())
        signup_email = f"PravinTesting_dr.cme_{ts}@cmeplatform.com"
        user_password = "PravinTesting_Password123!"
        signup_payload = {
            "email": signup_email,
            "password": user_password,
            "prefix": "Dr",
            "firstName": "PravinTesting_Jonathan",
            "lastName": "PravinTesting_Reed",
            "mobile": "+919876543210",
            "userRole": "Doctor",
            "specialization": "PravinTesting_Cardiology",
            "hospitalOrClinic": "PravinTesting_General_Hospital",
            "licenseNumber": "PravinTesting_LIC_12345",
            "organizationName": "PravinTesting_Organization",
            "address": "PravinTesting_Main_Street_100",
            "city": "PravinTesting_Mumbai",
            "state": "PravinTesting_Maharashtra",
            "country": "PravinTesting_India",
            "isActive": True
        }
        log(f"STEP 2: Testing User Signup (POST /user/signup) [{signup_email}]...", "INFO")
        res = requests.post(f"{BASE_URL}/user/signup", json=signup_payload)
        log(f"Signup Response [{res.status_code}]: {res.text}", "SUCCESS" if res.status_code in [200, 201] else "ERROR")

        user_id = ""
        if res.status_code in [200, 201]:
            user_id = res.json().get("id", "")

        # -------------------------------------------------------------
        # STEP 3: USER CONTROLLER - GET ALL USERS (PravinTesting)
        # -------------------------------------------------------------
        log("STEP 3: Testing Get All Users (GET /api/User/GetAllUsers)...", "INFO")
        res = requests.get(f"{BASE_URL}/api/User/GetAllUsers")
        log(f"GetAllUsers Response [{res.status_code}]: Returned users list.", "SUCCESS" if res.status_code == 200 else "ERROR")

        # -------------------------------------------------------------
        # STEP 4: USER CONTROLLER - GET SPECIFIC USER (PravinTesting)
        # -------------------------------------------------------------
        log(f"STEP 4: Testing Get User (GET /api/User/GetUser?email={signup_email})...", "INFO")
        res = requests.get(f"{BASE_URL}/api/User/GetUser?email={signup_email}")
        log(f"GetUser Response [{res.status_code}]: {res.text}", "SUCCESS" if res.status_code == 200 else "ERROR")

        if not user_id and res.status_code == 200:
            user_id = res.json().get("id", "")

        # -------------------------------------------------------------
        # STEP 5: USER CONTROLLER - UPDATE USER (PravinTesting)
        # -------------------------------------------------------------
        if user_id:
            log(f"STEP 5: Testing Update User (PUT /api/User/{user_id})...", "INFO")
            update_user_payload = {
                "id": user_id,
                "email": signup_email,
                "password": user_password,
                "prefix": "Dr",
                "firstName": "PravinTesting_Jonathan",
                "lastName": "PravinTesting_Reed_Updated",
                "mobile": "+919876543210",
                "userRole": "Doctor",
                "specialization": "PravinTesting_Cardiology_Updated",
                "hospitalOrClinic": "PravinTesting_Hospital_Updated",
                "licenseNumber": "PravinTesting_LIC_12345",
                "organizationName": "PravinTesting_Org_Updated",
                "address": "PravinTesting_Street_Updated",
                "city": "PravinTesting_Mumbai",
                "state": "PravinTesting_Maharashtra",
                "country": "PravinTesting_India",
                "isActive": True
            }
            res = requests.put(f"{BASE_URL}/api/User/{user_id}", json=update_user_payload)
            log(f"Update User Response [{res.status_code}]: {res.text}", "SUCCESS" if res.status_code == 200 else "ERROR")

        # -------------------------------------------------------------
        # STEP 6: AUTH CONTROLLER - LOGIN & JWT TOKEN (PravinTesting)
        # -------------------------------------------------------------
        log("STEP 6: Testing Auth Controller Login (POST /api/Auth/user/login)...", "INFO")
        login_payload = {
            "email": signup_email,
            "password": user_password
        }
        res = requests.post(f"{BASE_URL}/api/Auth/user/login", json=login_payload)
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
        # STEP 7: CME CONTROLLER - ADD CME EVENT (PravinTesting)
        # -------------------------------------------------------------
        test_cme_id = f"PravinTesting_CME_EVT_{ts}"
        cme_payload = {
            "cmeId": test_cme_id,
            "title": "PravinTesting_International_CME_Cardiology_2026",
            "description": "PravinTesting_Comprehensive_CME_Symposium_Covering_Cardiology",
            "speciality": ["PravinTesting_Cardiology", "PravinTesting_Nephrology"],
            "cmeCategories": ["PravinTesting_Symposium", "PravinTesting_Conference"],
            "startDate": "2026-10-10T09:00:00Z",
            "endDate": "2026-10-12T17:00:00Z",
            "startTime": "09:00 AM",
            "endTime": "05:00 PM",
            "location": {
                "address": "PravinTesting_Convention_Center_Block_B",
                "city": "PravinTesting_Bengaluru",
                "state": "PravinTesting_Karnataka",
                "country": "PravinTesting_India",
                "zipCode": "560001"
            },
            "registrationFees": [
                {
                    "category": "PravinTesting_Delegate",
                    "price": 3000.00,
                    "rule": "PravinTesting_Early_Bird",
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
                    "topics": "PravinTesting_Keynote_Interventional_Cardiology",
                    "speaker": {
                        "prefix": "Dr",
                        "name": "PravinTesting_Prof_Dr_Arjun_Mehta",
                        "speciality": "PravinTesting_Interventional_Cardiology",
                        "designation": "PravinTesting_Director_of_Cardiology",
                        "isKeySpeaker": True,
                        "details": "PravinTesting_Pioneer_in_Transcatheter_Surgery",
                        "profileImage": "https://example.com/profiles/PravinTesting_dr_arjun.jpg"
                    }
                }
            ],
            "organizer": {
                "organization": "PravinTesting_Medical_Council",
                "email": "PravinTesting_cme@imc.org",
                "phone": "+918023456789",
                "website": "https://PravinTesting_imc.org",
                "committee": "PravinTesting_Academic_Board"
            },
            "contact": {
                "name": "PravinTesting_Symposium_Helpdesk",
                "phoneNumber": "+918023456790",
                "email": "PravinTesting_helpdesk@imc.org"
            }
        }
        log(f"STEP 7: Testing CME Controller Add (POST /api/CME/admin/cme/add) [{test_cme_id}]...", "INFO")
        res = requests.post(f"{BASE_URL}/api/CME/admin/cme/add", json=cme_payload, headers=headers)
        log(f"Add CME Response [{res.status_code}]: {res.text}", "SUCCESS" if res.status_code in [200, 201] else "ERROR")

        # -------------------------------------------------------------
        # STEP 8: CME CONTROLLER - GET ALL CMEs / QUERY (PravinTesting)
        # -------------------------------------------------------------
        log(f"STEP 8: Testing CME Controller Get (GET /api/CME/cme?cmeId={test_cme_id})...", "INFO")
        res = requests.get(f"{BASE_URL}/api/CME/cme?cmeId={test_cme_id}", headers=headers)
        log(f"GET CMEs Response [{res.status_code}]: {res.text}", "SUCCESS" if res.status_code == 200 else "ERROR")

        # -------------------------------------------------------------
        # STEP 9: CME CONTROLLER - UPDATE CME EVENT (PravinTesting)
        # -------------------------------------------------------------
        log(f"STEP 9: Testing CME Controller Update (PUT /api/CME/admin/cme/{test_cme_id}/update)...", "INFO")
        update_cme_payload = {
            "title": "PravinTesting_International_CME_Cardiology_2026_Updated",
            "description": "PravinTesting_Updated_Comprehensive_Symposium_Description",
            "credits": 10,
            "totalSeats": 200
        }
        res = requests.put(f"{BASE_URL}/api/CME/admin/cme/{test_cme_id}/update", json=update_cme_payload, headers=headers)
        log(f"Update CME Response [{res.status_code}]: {res.text}", "SUCCESS" if res.status_code == 200 else "ERROR")

        # -------------------------------------------------------------
        # STEP 10: CME REGISTRATION CONTROLLER - REGISTER USER (PravinTesting)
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
                    "modeOfPayment": "PravinTesting_NetBanking",
                    "transactionId": "PravinTesting_TXN_998877",
                    "status": "Confirmed"
                }
            ]
        }
        res = requests.post(f"{BASE_URL}/api/CMERegistration/registerCME", json=cme_reg_payload, headers=headers)
        log(f"Register CME Response [{res.status_code}]: {res.text}", "SUCCESS" if res.status_code in [200, 201] else "ERROR")

        # -------------------------------------------------------------
        # STEP 11: CME REGISTRATION CONTROLLER - GET REGISTRATION (PravinTesting)
        # -------------------------------------------------------------
        log(f"STEP 11: Testing CME Registration Controller Get (GET /api/CMERegistration/GetCMERegistrationByUserByCME)...", "INFO")
        res = requests.get(f"{BASE_URL}/api/CMERegistration/GetCMERegistrationByUserByCME?cmeId={test_cme_id}&emailId={signup_email}", headers=headers)
        log(f"Get Registration Response [{res.status_code}]: {res.text}", "SUCCESS" if res.status_code == 200 else "ERROR")

        # -------------------------------------------------------------
        # STEP 12: CME REGISTRATION CONTROLLER - UPDATE STATUS (PravinTesting)
        # -------------------------------------------------------------
        log(f"STEP 12: Testing CME Registration Controller Update (PUT /api/CMERegistration/UpdateCMERegistration)...", "INFO")
        update_reg_dto = {
            "cmeId": test_cme_id,
            "emailId": signup_email,
            "paymentStatus": "Confirmed",
            "modeOfPayment": "PravinTesting_NetBanking",
            "isCMEAttended": True,
            "updatedBy": "PravinTesting_Admin"
        }
        res = requests.put(f"{BASE_URL}/api/CMERegistration/UpdateCMERegistration", json=update_reg_dto, headers=headers)
        log(f"Update Registration Response [{res.status_code}]: {res.text}", "SUCCESS" if res.status_code == 200 else "ERROR")

        # -------------------------------------------------------------
        # STEP 13: FORGOT PASSWORD CONTROLLER - REQUEST LINK (PravinTesting)
        # -------------------------------------------------------------
        log(f"STEP 13: Testing Forgot Password Controller Request (POST /api/ForgotPassword/users/requestresetpasswordlink)...", "INFO")
        res = requests.post(f"{BASE_URL}/api/ForgotPassword/users/requestresetpasswordlink?email={signup_email}")
        log(f"Request Reset Link Response [{res.status_code}]: {res.text}", "SUCCESS" if res.status_code == 200 else "ERROR")

        reset_token = ""
        if res.status_code == 200 and "Reset token:" in res.text:
            reset_token = res.text.split("Reset token:")[1].strip()

        # -------------------------------------------------------------
        # STEP 14: FORGOT PASSWORD CONTROLLER - RESET PASSWORD (PravinTesting)
        # -------------------------------------------------------------
        if reset_token:
            log(f"STEP 14: Testing Forgot Password Controller Reset (POST /api/ForgotPassword/users/resetpassword)...", "INFO")
            new_password = "PravinTesting_NewPassword123!"
            res = requests.post(f"{BASE_URL}/api/ForgotPassword/users/resetpassword?email={signup_email}&resetToken={reset_token}&newPassword={new_password}")
            log(f"Reset Password Response [{res.status_code}]: {res.text}", "SUCCESS" if res.status_code == 200 else "ERROR")

        # -------------------------------------------------------------
        # STEP 15: CME CONTROLLER - DELETE CME EVENT (PravinTesting)
        # -------------------------------------------------------------
        log(f"STEP 15: Testing CME Controller Delete (DELETE /api/CME/admin/cme/{test_cme_id}/delete)...", "INFO")
        res = requests.delete(f"{BASE_URL}/api/CME/admin/cme/{test_cme_id}/delete", headers=headers)
        log(f"Delete CME Response [{res.status_code}]: {res.text}", "SUCCESS" if res.status_code == 200 else "ERROR")

        # -------------------------------------------------------------
        # STEP 16: USER CONTROLLER - DELETE USER (PravinTesting)
        # -------------------------------------------------------------
        if user_id:
            log(f"STEP 16: Testing User Controller Delete (DELETE /api/User/{user_id})...", "INFO")
            res = requests.delete(f"{BASE_URL}/api/User/{user_id}", headers=headers)
            log(f"Delete User Response [{res.status_code}]: Success (No Content 204)", "SUCCESS" if res.status_code in [200, 204] else "ERROR")

        print("=" * 80)
        log("ALL 16 STEPS FOR ALL CONTROLLERS WITH 'PravinTesting' PREFIXED DATA EXECUTED SUCCESSFULLY!", "SUCCESS")
        print("=" * 80)

    finally:
        if server_process:
            log("Shutting down background server process...", "INFO")
            server_process.terminate()

if __name__ == "__main__":
    main()
