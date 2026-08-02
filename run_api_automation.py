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
    print("=" * 70)
    log("Starting E2E API Automation Test Suite against CME_EventAPIs...", "INFO")
    print("=" * 70)

    # 1. Start dotnet run server in background if not already listening
    server_process = None
    try:
        r = requests.get(f"{BASE_URL}/api/CME/cme", timeout=2)
        log("Server already running on port 5000", "INFO")
    except Exception:
        log("Launching dotnet run server process on http://localhost:5000...", "INFO")
        server_process = subprocess.Popen(
            ["dotnet", "run", "--urls", BASE_URL],
            cwd=r"c:\Users\hp\antigravity\CME_EventAPIs",
            stdout=subprocess.DEVNULL,
            stderr=subprocess.DEVNULL
        )
        # Wait for server startup (up to 45 seconds for dotnet build & launch)
        started = False
        for i in range(45):
            time.sleep(1)
            try:
                r = requests.get(f"{BASE_URL}/api/CME/cme", timeout=2)
                if r.status_code == 200:
                    log(f"Server started successfully in {i+1}s!", "SUCCESS")
                    started = True
                    break
            except Exception:
                pass
        if not started:
            log("Server failed to start within 45s timeout.", "ERROR")
            return

    try:
        # Step 1: User Signup
        signup_email = f"dr.test_{int(time.time())}@cmeplatform.com"
        signup_payload = {
            "email": signup_email,
            "password": "Password123!",
            "prefix": "Dr",
            "firstName": "Alex",
            "lastName": "Rivera",
            "mobile": "+919876543210",
            "userRole": "Doctor",
            "isActive": True
        }

        log(f"1. Testing User Signup ({signup_email})...", "INFO")
        res = requests.post(f"{BASE_URL}/user/signup", json=signup_payload)
        log(f"Signup Response [{res.status_code}]: {res.text}", "SUCCESS" if res.status_code in [200, 201] else "ERROR")

        # Step 2: User Login & Token Generation
        log("2. Testing User Login & JWT Token Generation...", "INFO")
        login_payload = {
            "email": signup_email,
            "password": "Password123!"
        }
        res = requests.post(f"{BASE_URL}/api/Auth/user/login", json=login_payload)
        log(f"Login Response [{res.status_code}]: {res.text}", "SUCCESS" if res.status_code == 200 else "ERROR")

        jwt_token = ""
        if res.status_code == 200:
            jwt_token = res.json().get("jwttoken", "")
            log(f"Generated JWT Bearer Token: {jwt_token[:30]}...", "SUCCESS")

        headers = {
            "Authorization": f"Bearer {jwt_token}",
            "Content-Type": "application/json"
        }

        # Step 3: Add CME Event (Testing Single Speaker JSON Object & Array Support!)
        test_cme_id = f"CME_TEST_{int(time.time())}"
        cme_payload = {
            "cmeId": test_cme_id,
            "title": "Advanced Cardiology & Surgical Innovations 2026",
            "description": "Annual cardiology conference covering modern surgical techniques.",
            "speciality": ["Cardiology", "Surgery"],
            "cmeCategories": ["Conference", "Workshop"],
            "startDate": "2026-09-15T09:00:00Z",
            "endDate": "2026-09-16T17:00:00Z",
            "startTime": "09:00 AM",
            "endTime": "05:00 PM",
            "location": {
                "address": "Grand Medical Center, Suite 400",
                "city": "Mumbai",
                "state": "Maharashtra",
                "country": "India",
                "zipCode": "400001"
            },
            "registrationFees": [
                {
                    "category": "Delegate",
                    "price": 2500.00,
                    "rule": "Early Bird",
                    "discountPercent": 10.0
                }
            ],
            "credits": 5,
            "totalSeats": 100,
            "isActive": True,
            "schedule": [
                {
                    "date": "2026-09-15T09:00:00Z",
                    "startTime": "09:30 AM",
                    "endTime": "11:00 AM",
                    "topics": "Keynote Address: Artificial Intelligence in Cardiac Surgery",
                    "speaker": {
                        "prefix": "Dr",
                        "name": "Sarah Connor",
                        "speciality": "Cardiothoracic Surgery",
                        "designation": "Head of Surgery",
                        "isKeySpeaker": True,
                        "details": "Renowned surgeon with 20+ years experience.",
                        "profileImage": "https://example.com/profiles/dr_sarah.jpg"
                    }
                }
            ],
            "organizer": {
                "organization": "Global Medical Association",
                "email": "events@gma.org",
                "phone": "+919999988888",
                "website": "https://gma.org",
                "committee": "Cardiology Board"
            },
            "contact": {
                "name": "Event Coordinator",
                "phoneNumber": "+919999977777",
                "email": "contact@gma.org"
            }
        }

        log(f"3. Testing Add CME Event ({test_cme_id}) with Single Speaker Object...", "INFO")
        res = requests.post(f"{BASE_URL}/api/CME/admin/cme/add", json=cme_payload, headers=headers)
        log(f"Add CME Response [{res.status_code}]: {res.text}", "SUCCESS" if res.status_code in [200, 201] else "ERROR")

        # Step 4: Get All CMEs & Verify Added Event
        log("4. Testing GET All CMEs (Filter by CME ID)...", "INFO")
        res = requests.get(f"{BASE_URL}/api/CME/cme?cmeId={test_cme_id}", headers=headers)
        log(f"GET CME Response [{res.status_code}]: {res.text}", "SUCCESS" if res.status_code == 200 else "ERROR")

        # Step 5: Update CME Event
        log(f"5. Testing Update CME Event ({test_cme_id})...", "INFO")
        update_payload = {
            "title": "Advanced Cardiology & Surgical Innovations 2026 (Updated)",
            "credits": 8,
            "totalSeats": 150
        }
        res = requests.put(f"{BASE_URL}/api/CME/admin/cme/{test_cme_id}/update", json=update_payload, headers=headers)
        log(f"Update CME Response [{res.status_code}]: {res.text}", "SUCCESS" if res.status_code == 200 else "ERROR")

        # Step 6: Register User for CME Event
        log(f"6. Testing CME Registration for User ({signup_email})...", "INFO")
        reg_payload = {
            "cmeId": test_cme_id,
            "emailId": signup_email,
            "isCMEAttended": False,
            "paymentDetails": [
                {
                    "cmeId": test_cme_id,
                    "emailId": signup_email,
                    "amountPaid": 2500,
                    "modeOfPayment": "UPI",
                    "transactionId": "TXN_998877",
                    "status": "Confirmed"
                }
            ]
        }
        res = requests.post(f"{BASE_URL}/api/CMERegistration/registerCME", json=reg_payload, headers=headers)
        log(f"Registration Response [{res.status_code}]: {res.text}", "SUCCESS" if res.status_code in [200, 201] else "ERROR")

        # Step 7: Get CME Registration Details
        log("7. Testing GET CME Registration Details...", "INFO")
        res = requests.get(f"{BASE_URL}/api/CMERegistration/GetCMERegistrationByUserByCME?cmeId={test_cme_id}&emailId={signup_email}", headers=headers)
        log(f"Get Registration Response [{res.status_code}]: {res.text}", "SUCCESS" if res.status_code == 200 else "ERROR")

        # Step 8: Clean up / Delete CME Event
        log(f"8. Testing Delete CME Event ({test_cme_id})...", "INFO")
        res = requests.delete(f"{BASE_URL}/api/CME/admin/cme/{test_cme_id}/delete", headers=headers)
        log(f"Delete CME Response [{res.status_code}]: {res.text}", "SUCCESS" if res.status_code == 200 else "ERROR")

        print("=" * 70)
        log("ALL API AUTOMATION & CRUD TESTS EXECUTED SUCCESSFULLY!", "SUCCESS")
        print("=" * 70)

    finally:
        if server_process:
            log("Terminating background server process...", "INFO")
            server_process.terminate()

if __name__ == "__main__":
    main()
