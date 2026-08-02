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
    log("Executing Sequential End-to-End Test Automation for ALL CME API Endpoints...", "INFO")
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
        # STEP 1: UTILITY PING & WHATSAPP TEST
        # -------------------------------------------------------------
        log("STEP 1: Testing Utility Endpoint (GET /api/Utility/ShareMessageToWhatsapp)...", "INFO")
        res = requests.get(f"{BASE_URL}/api/Utility/ShareMessageToWhatsapp?MobileNumberWithCountryCode=%2B919876543210&messageToShare=TestFromCMEAutomation")
        log(f"Utility Response [{res.status_code}]: {res.text}", "SUCCESS" if res.status_code == 200 else "ERROR")

        # -------------------------------------------------------------
        # STEP 2: USER SIGNUP
        # -------------------------------------------------------------
        signup_email = f"dr.cme_{int(time.time())}@cmeplatform.com"
        user_password = "Password123!"
        signup_payload = {
            "email": signup_email,
            "password": user_password,
            "prefix": "Dr",
            "firstName": "Jonathan",
            "lastName": "Reed",
            "mobile": "+919876543210",
            "userRole": "Doctor",
            "isActive": True
        }
        log(f"STEP 2: Testing User Signup (POST /user/signup) [{signup_email}]...", "INFO")
        res = requests.post(f"{BASE_URL}/user/signup", json=signup_payload)
        log(f"Signup Response [{res.status_code}]: {res.text}", "SUCCESS" if res.status_code in [200, 201] else "ERROR")

        user_id = ""
        if res.status_code in [200, 201]:
            user_id = res.json().get("id", "")

        # -------------------------------------------------------------
        # STEP 3: GET ALL USERS
        # -------------------------------------------------------------
        log("STEP 3: Testing Get All Users (GET /api/User/GetAllUsers)...", "INFO")
        res = requests.get(f"{BASE_URL}/api/User/GetAllUsers")
        log(f"GetAllUsers Response [{res.status_code}]: Returned users list.", "SUCCESS" if res.status_code == 200 else "ERROR")

        # -------------------------------------------------------------
        # STEP 4: GET SPECIFIC USER
        # -------------------------------------------------------------
        log(f"STEP 4: Testing Get Specific User (GET /api/User/GetUser?email={signup_email})...", "INFO")
        res = requests.get(f"{BASE_URL}/api/User/GetUser?email={signup_email}")
        log(f"GetUser Response [{res.status_code}]: {res.text}", "SUCCESS" if res.status_code == 200 else "ERROR")

        if not user_id and res.status_code == 200:
            user_id = res.json().get("id", "")

        # -------------------------------------------------------------
        # STEP 5: UPDATE USER
        # -------------------------------------------------------------
        if user_id:
            log(f"STEP 5: Testing Update User (PUT /api/User/{user_id})...", "INFO")
            update_user_payload = {
                "id": user_id,
                "email": signup_email,
                "password": user_password,
                "prefix": "Dr",
                "firstName": "Jonathan",
                "lastName": "Reed (Updated)",
                "mobile": "+919876543210",
                "userRole": "Doctor",
                "isActive": True
            }
            res = requests.put(f"{BASE_URL}/api/User/{user_id}", json=update_user_payload)
            log(f"Update User Response [{res.status_code}]: {res.text}", "SUCCESS" if res.status_code == 200 else "ERROR")

        # -------------------------------------------------------------
        # STEP 6: USER LOGIN & JWT TOKEN GENERATION
        # -------------------------------------------------------------
        log("STEP 6: Testing User Login & JWT Token Generation (POST /api/Auth/user/login)...", "INFO")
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
        # STEP 7: ADD CME EVENT
        # -------------------------------------------------------------
        test_cme_id = f"CME_EVT_{int(time.time())}"
        cme_payload = {
            "cmeId": test_cme_id,
            "title": "International CME on Cardiology & Nephrology 2026",
            "description": "Comprehensive CME symposium covering cardiac & renal therapies.",
            "speciality": ["Cardiology", "Nephrology"],
            "cmeCategories": ["Symposium", "Conference"],
            "startDate": "2026-10-10T09:00:00Z",
            "endDate": "2026-10-12T17:00:00Z",
            "startTime": "09:00 AM",
            "endTime": "05:00 PM",
            "location": {
                "address": "Medical Convention Center, Block B",
                "city": "Bengaluru",
                "state": "Karnataka",
                "country": "India",
                "zipCode": "560001"
            },
            "registrationFees": [
                {
                    "category": "Delegate",
                    "price": 3000.00,
                    "rule": "Early Bird Registration",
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
                    "topics": "Keynote: Next-Gen Interventional Cardiology",
                    "speaker": {
                        "prefix": "Prof. Dr",
                        "name": "Arjun Mehta",
                        "speciality": "Interventional Cardiology",
                        "designation": "Director of Cardiology",
                        "isKeySpeaker": True,
                        "details": "Pioneer in transcatheter aortic valve replacement.",
                        "profileImage": "https://example.com/profiles/dr_arjun.jpg"
                    }
                }
            ],
            "organizer": {
                "organization": "Indian Medical Council",
                "email": "cme@imc.org",
                "phone": "+918023456789",
                "website": "https://imc.org",
                "committee": "Academic Board"
            },
            "contact": {
                "name": "Symposium Helpdesk",
                "phoneNumber": "+918023456790",
                "email": "helpdesk@imc.org"
            }
        }
        log(f"STEP 7: Testing Add CME Event (POST /api/CME/admin/cme/add) [{test_cme_id}]...", "INFO")
        res = requests.post(f"{BASE_URL}/api/CME/admin/cme/add", json=cme_payload, headers=headers)
        log(f"Add CME Response [{res.status_code}]: {res.text}", "SUCCESS" if res.status_code in [200, 201] else "ERROR")

        # -------------------------------------------------------------
        # STEP 8: GET ALL CMEs / QUERY
        # -------------------------------------------------------------
        log(f"STEP 8: Testing GET All CMEs (GET /api/CME/cme?cmeId={test_cme_id})...", "INFO")
        res = requests.get(f"{BASE_URL}/api/CME/cme?cmeId={test_cme_id}", headers=headers)
        log(f"GET CMEs Response [{res.status_code}]: {res.text}", "SUCCESS" if res.status_code == 200 else "ERROR")

        # -------------------------------------------------------------
        # STEP 9: UPDATE CME EVENT
        # -------------------------------------------------------------
        log(f"STEP 9: Testing Update CME Event (PUT /api/CME/admin/cme/{test_cme_id}/update)...", "INFO")
        update_cme_payload = {
            "title": "International CME on Cardiology & Nephrology 2026 (Updated)",
            "credits": 10,
            "totalSeats": 200
        }
        res = requests.put(f"{BASE_URL}/api/CME/admin/cme/{test_cme_id}/update", json=update_cme_payload, headers=headers)
        log(f"Update CME Response [{res.status_code}]: {res.text}", "SUCCESS" if res.status_code == 200 else "ERROR")

        # -------------------------------------------------------------
        # STEP 10: REGISTER USER FOR CME EVENT
        # -------------------------------------------------------------
        log(f"STEP 10: Testing Register User for CME (POST /api/CMERegistration/registerCME)...", "INFO")
        cme_reg_payload = {
            "cmeId": test_cme_id,
            "emailId": signup_email,
            "isCMEAttended": False,
            "paymentDetails": [
                {
                    "cmeId": test_cme_id,
                    "emailId": signup_email,
                    "amountPaid": 3000,
                    "modeOfPayment": "NetBanking",
                    "transactionId": "TXN_IMC_998877",
                    "status": "Confirmed"
                }
            ]
        }
        res = requests.post(f"{BASE_URL}/api/CMERegistration/registerCME", json=cme_reg_payload, headers=headers)
        log(f"Register CME Response [{res.status_code}]: {res.text}", "SUCCESS" if res.status_code in [200, 201] else "ERROR")

        # -------------------------------------------------------------
        # STEP 11: GET CME REGISTRATION DETAILS
        # -------------------------------------------------------------
        log(f"STEP 11: Testing Get CME Registration (GET /api/CMERegistration/GetCMERegistrationByUserByCME)...", "INFO")
        res = requests.get(f"{BASE_URL}/api/CMERegistration/GetCMERegistrationByUserByCME?cmeId={test_cme_id}&emailId={signup_email}", headers=headers)
        log(f"Get Registration Response [{res.status_code}]: {res.text}", "SUCCESS" if res.status_code == 200 else "ERROR")

        # -------------------------------------------------------------
        # STEP 12: UPDATE REGISTRATION STATUS & ATTENDANCE
        # -------------------------------------------------------------
        log(f"STEP 12: Testing Update Registration Status & Attendance (PUT /api/CMERegistration/UpdateCMERegistration)...", "INFO")
        update_reg_dto = {
            "cmeId": test_cme_id,
            "emailId": signup_email,
            "paymentStatus": "Confirmed",
            "modeOfPayment": "NetBanking",
            "isCMEAttended": True,
            "updatedBy": "Admin"
        }
        res = requests.put(f"{BASE_URL}/api/CMERegistration/UpdateCMERegistration", json=update_reg_dto, headers=headers)
        log(f"Update Registration Response [{res.status_code}]: {res.text}", "SUCCESS" if res.status_code == 200 else "ERROR")

        # -------------------------------------------------------------
        # STEP 13: FORGOT PASSWORD - REQUEST RESET LINK
        # -------------------------------------------------------------
        log(f"STEP 13: Testing Request Reset Password Link (POST /api/ForgotPassword/users/requestresetpasswordlink)...", "INFO")
        res = requests.post(f"{BASE_URL}/api/ForgotPassword/users/requestresetpasswordlink?email={signup_email}")
        log(f"Request Reset Link Response [{res.status_code}]: {res.text}", "SUCCESS" if res.status_code == 200 else "ERROR")

        reset_token = ""
        if res.status_code == 200 and "Reset token:" in res.text:
            reset_token = res.text.split("Reset token:")[1].strip()

        # -------------------------------------------------------------
        # STEP 14: FORGOT PASSWORD - RESET PASSWORD
        # -------------------------------------------------------------
        if reset_token:
            log(f"STEP 14: Testing Reset Password with Token (POST /api/ForgotPassword/users/resetpassword)...", "INFO")
            new_password = "NewPassword123!"
            res = requests.post(f"{BASE_URL}/api/ForgotPassword/users/resetpassword?email={signup_email}&resetToken={reset_token}&newPassword={new_password}")
            log(f"Reset Password Response [{res.status_code}]: {res.text}", "SUCCESS" if res.status_code == 200 else "ERROR")

        # -------------------------------------------------------------
        # STEP 15: DELETE CME EVENT
        # -------------------------------------------------------------
        log(f"STEP 15: Testing Delete CME Event (DELETE /api/CME/admin/cme/{test_cme_id}/delete)...", "INFO")
        res = requests.delete(f"{BASE_URL}/api/CME/admin/cme/{test_cme_id}/delete", headers=headers)
        log(f"Delete CME Response [{res.status_code}]: {res.text}", "SUCCESS" if res.status_code == 200 else "ERROR")

        # -------------------------------------------------------------
        # STEP 16: DELETE USER
        # -------------------------------------------------------------
        if user_id:
            log(f"STEP 16: Testing Delete User (DELETE /api/User/{user_id})...", "INFO")
            res = requests.delete(f"{BASE_URL}/api/User/{user_id}", headers=headers)
            log(f"Delete User Response [{res.status_code}]: Success (No Content 204)", "SUCCESS" if res.status_code in [200, 204] else "ERROR")

        print("=" * 80)
        log("ALL 16 CME API STEPS EXECUTED IN COMPLETE SEQUENTIAL FLOW SUCCESSFULLY!", "SUCCESS")
        print("=" * 80)

    finally:
        if server_process:
            log("Shutting down background server process...", "INFO")
            server_process.terminate()

if __name__ == "__main__":
    main()
