#!/usr/bin/env python3
"""
================================================================================
CME EVENT PLATFORM - COMPLETE SINGLE USER & CME DATASET SEEDER
================================================================================
This script inserts a 100% complete, fully populated single dataset into MongoDB
for:
  1. One Complete Doctor User
  2. One Complete Organizer User
  3. One Complete Admin User
  4. One Complete CME Event (with complete schedule, speakers, location, fees, payment)
  5. One Complete CME Registration (with complete payment, attendance, certificate & attachments)

Usage:
    python export_and_seed_complete_dataset.py
================================================================================
"""

import sys
import os
import json
from datetime import datetime, timedelta
try:
    from pymongo import MongoClient
except ImportError:
    print("[ERROR] PyMongo is required. Run 'pip install pymongo dnspython' first.")
    sys.exit(1)

MONGO_URI = "mongodb+srv://cme:cme123@cluster0.seymihq.mongodb.net/?retryWrites=true&w=majority"
DB_NAME = "CME"

def get_current_utc():
    return datetime.utcnow()

def run_complete_dataset_seed():
    now = get_current_utc()

    print("=" * 80)
    print("[INFO] SEEDING 100% COMPLETE DATASET FOR ONE USER & ONE CME RESPECTIVELY")
    print("=" * 80)

    try:
        client = MongoClient(MONGO_URI, serverSelectionTimeoutMS=10000)
        db = client[DB_NAME]
        client.admin.command('ping')
        print("[SUCCESS] MongoDB connection established successfully!\n")
    except Exception as e:
        print(f"[ERROR] Connection failed: {e}")
        sys.exit(1)

    users_col = db["users"]
    cmes_col = db["cmes"]
    regs_col = db["cme_registration"]

    # --------------------------------------------------------------------------
    # 1. ONE COMPLETE DOCTOR USER
    # --------------------------------------------------------------------------
    doctor_user = {
        "Email": "dr.complete.sample@cmeplatform.com",
        "Password": "DoctorP@ssword2026!",
        "ResetPasswordToken": None,
        "IsActive": True,
        "Prefix": "Dr",
        "FirstName": "Rajesh",
        "LastName": "Kulkarni",
        "Mobile": "+919823012345",
        "UserRole": "Doctor",
        "Organization": False,
        "Specialization": "Cardiology",
        "HospitalOrClinic": "Apex Heart & Vascular Institute",
        "LicenseNumber": "MMC-2015-88990",
        "Experience": 12.5,
        "Education": "MBBS (KEM Hospital), MD (General Medicine)",
        "HigherEducation": "DM (Cardiology - AIIMS New Delhi), FESC",
        "ProfessionalExperiences": [
            {
                "Employer": "Apex Heart Institute",
                "StartDate": now - timedelta(days=365*6),
                "EndDate": None,
                "Designation": "Chief Interventional Cardiologist",
                "Description": "Leading TAVI and complex coronary intervention programs."
            },
            {
                "Employer": "Ruby Hall Clinic",
                "StartDate": now - timedelta(days=365*10),
                "EndDate": now - timedelta(days=365*6),
                "Designation": "Consultant Cardiologist",
                "Description": "Managed inpatient cardiology ward and cath lab operations."
            }
        ],
        "RegisteredEvents": 1,
        "TotalCreditPoints": 8,
        "Certificates": ["CERT-2026-COMPLETE-CARDIO-101"],
        "OrganizationName": "Kulkarni Cardiology Clinic",
        "PrimaryPhone": "+919823012345",
        "SecondaryPhone": "+919823012346",
        "Address": "Suite 501, Millennium Star Building, Dhole Patil Road",
        "City": "Pune",
        "State": "Maharashtra",
        "Country": "India",
        "ExecutiveMembers": [],
        "CreatedEvents": 0,
        "CreatedAt": now - timedelta(days=30),
        "CreatedBy": "dr.complete.sample@cmeplatform.com(Doctor)",
        "UpdatedAt": now - timedelta(days=1),
        "UpdatedBy": "dr.complete.sample@cmeplatform.com"
    }

    # --------------------------------------------------------------------------
    # 2. ONE COMPLETE ORGANIZER USER
    # --------------------------------------------------------------------------
    organizer_user = {
        "Email": "organizer.complete.sample@cmeplatform.com",
        "Password": "OrganizerP@ssword2026!",
        "ResetPasswordToken": None,
        "IsActive": True,
        "Prefix": "Dr",
        "FirstName": "Sanjay",
        "LastName": "Deshpande",
        "Mobile": "+919890123456",
        "UserRole": "Organizer",
        "Organization": True,
        "Specialization": "Cardiovascular Education",
        "HospitalOrClinic": "Maharashtra Medical Foundation",
        "LicenseNumber": "ORG-LIC-2026-99",
        "Experience": 20.0,
        "Education": "MBBS, MD",
        "HigherEducation": "Fellowship in Medical Education",
        "ProfessionalExperiences": [],
        "RegisteredEvents": 0,
        "TotalCreditPoints": 0,
        "Certificates": [],
        "OrganizationName": "Maharashtra Cardiology Association (MCA)",
        "PrimaryPhone": "+919890123456",
        "SecondaryPhone": "+919890123457",
        "Address": "MCA Bhavan, Senapati Bapat Road",
        "City": "Pune",
        "State": "Maharashtra",
        "Country": "India",
        "ExecutiveMembers": [
            {
                "FullName": "Dr. Vivek Joshi",
                "Designation": "Vice President",
                "ContactNumber": "+919890123458"
            },
            {
                "FullName": "Dr. Smita Patil",
                "Designation": "Treasurer",
                "ContactNumber": "+919890123459"
            }
        ],
        "CreatedEvents": 5,
        "CreatedAt": now - timedelta(days=60),
        "CreatedBy": "Admin",
        "UpdatedAt": None,
        "UpdatedBy": None
    }

    # --------------------------------------------------------------------------
    # 3. ONE COMPLETE ADMIN USER
    # --------------------------------------------------------------------------
    admin_user = {
        "Email": "admin.complete.sample@cmeplatform.com",
        "Password": "AdminP@ssword2026!",
        "ResetPasswordToken": None,
        "IsActive": True,
        "Prefix": "Dr",
        "FirstName": "Super",
        "LastName": "Admin",
        "Mobile": "+919876500000",
        "UserRole": "Admin",
        "Organization": True,
        "Specialization": "National Healthcare Policy",
        "HospitalOrClinic": "CME Governance Bureau",
        "LicenseNumber": "ADM-2026-001",
        "Experience": 22.0,
        "Education": "MD, MHA",
        "HigherEducation": "DNB, FACPE",
        "ProfessionalExperiences": [],
        "RegisteredEvents": 0,
        "TotalCreditPoints": 0,
        "Certificates": [],
        "OrganizationName": "National Board of Medical Accreditation",
        "PrimaryPhone": "+919876500000",
        "SecondaryPhone": None,
        "Address": "Central Medical Complex",
        "City": "New Delhi",
        "State": "Delhi",
        "Country": "India",
        "ExecutiveMembers": [],
        "CreatedEvents": 10,
        "CreatedAt": now - timedelta(days=90),
        "CreatedBy": "System",
        "UpdatedAt": None,
        "UpdatedBy": None
    }

    # Save Users
    for u in [doctor_user, organizer_user, admin_user]:
        users_col.replace_one({"Email": u["Email"]}, u, upsert=True)
        print(f"[SUCCESS] Saved Complete User in MongoDB: {u['Email']} ({u['UserRole']})")

    # --------------------------------------------------------------------------
    # 4. ONE COMPLETE CME EVENT
    # --------------------------------------------------------------------------
    complete_cme = {
        "CMEId": "CME_COMPLETE_SAMPLE_2026",
        "Title": "Masterclass on Advanced Heart Failure & Transcatheter Valve Interventions 2026",
        "Description": "An exhaustive, 2-day flagship CME event bringing together global pioneers to discuss invasive hemodynamic monitoring, mechanical circulatory support (Impella/ECMO), structural heart interventions, and AI-driven echocardiography.",
        "Speciality": ["Cardiology", "Cardiothoracic Surgery", "Critical Care Medicine", "Radiology"],
        "CMECategories": ["Masterclass", "Conference", "Workshop", "Symposium"],
        "StartDate": now + timedelta(days=20),
        "EndDate": now + timedelta(days=21),
        "StartTime": "08:30 AM",
        "EndTime": "05:30 PM",
        "Location": {
            "Address": "JW Marriott Hotel & Convention Hall, SB Road",
            "City": "Pune",
            "State": "Maharashtra",
            "Country": "India",
            "ZipCode": "411053"
        },
        "RegistrationFees": [
            {
                "Category": "Consultant Cardiologist / Cardiac Surgeon",
                "Price": 4500.0,
                "Rule": "Early Bird 15% discount applied automatically",
                "DiscountPercent": 15.0
            },
            {
                "Category": "Postgraduate Trainee / Fellow",
                "Price": 2000.0,
                "Rule": "Valid Student ID or HOD Letter required at desk",
                "DiscountPercent": 10.0
            },
            {
                "Category": "International Delegate",
                "Price": 10000.0,
                "Rule": "Includes access to international faculty dinner",
                "DiscountPercent": 0.0
            }
        ],
        "Credits": 8,
        "TotalSeats": 200,
        "RegisteredSeats": 1,
        "IsActive": True,
        "Schedule": [
            {
                "Date": now + timedelta(days=20),
                "StartTime": "09:00 AM",
                "EndTime": "11:30 AM",
                "Topics": "Keynote 1: Transcatheter Mitral & Tricuspid Valve Repair Guidelines",
                "Speaker": [
                    {
                        "Prefix": "Dr",
                        "Name": "Prof. Dr. Arjun Mehta",
                        "Speciality": "Interventional Cardiology",
                        "Designation": "Director of Structural Heart Interventions",
                        "IsKeySpeaker": True,
                        "Details": "Pioneer in over 2,000 structural heart procedures across Asia-Pacific.",
                        "ProfileImage": "https://images.unsplash.com/photo-1622253692010-333f2da6031d?auto=format&fit=crop&w=400&q=80"
                    }
                ]
            },
            {
                "Date": now + timedelta(days=21),
                "StartTime": "02:00 PM",
                "EndTime": "04:30 PM",
                "Topics": "Hands-on Live Simulation: Impella & VA-ECMO Cannulation Workshop",
                "Speaker": [
                    {
                        "Prefix": "Dr",
                        "Name": "Rajesh Kulkarni",
                        "Speciality": "Cardiology",
                        "Designation": "Chief Interventional Cardiologist Apex Heart Institute",
                        "IsKeySpeaker": True,
                        "Details": "Specialist in complex high-risk PCI and mechanical circulatory support.",
                        "ProfileImage": "https://images.unsplash.com/photo-1537368910025-700350fe46c7?auto=format&fit=crop&w=400&q=80"
                    }
                ]
            }
        ],
        "Organizer": {
            "Organization": "Maharashtra Cardiology Association (MCA)",
            "Email": "organizer.complete.sample@cmeplatform.com",
            "Phone": "+919890123456",
            "Website": "https://mcacardio.org",
            "Committee": "Academic & Scientific Accreditation Council"
        },
        "Contact": {
            "Name": "Cardiology CME Secretariat Helpdesk",
            "PhoneNumber": "+919890123457",
            "Email": "secretariat@mcacardio.org"
        },
        "PaymentDetails": {
            "AccountNumber": "50100234567890",
            "AccountName": "Maharashtra Cardiology Association CME Fund",
            "IFSCCode": "HDFC0000456",
            "UPICode": "mcacme@hdfcbank"
        },
        "AdditionalInformation": [
            "Maharashtra Medical Council (MMC) 8 CME Credit Points Certified.",
            "Complimentary breakfast, lunch, and high-tea provided.",
            "E-Certificate issued upon completing 100% session attendance."
        ],
        "CME_BannerFlyerImageURL": "https://images.unsplash.com/photo-1576091160399-112ba8d25d1d?auto=format&fit=crop&w=1200&q=80"
    }

    cmes_col.replace_one({"CMEId": complete_cme["CMEId"]}, complete_cme, upsert=True)
    print(f"[SUCCESS] Saved Complete CME Event in MongoDB: {complete_cme['CMEId']} - '{complete_cme['Title'][:40]}...'")

    # --------------------------------------------------------------------------
    # 5. ONE COMPLETE CME REGISTRATION
    # --------------------------------------------------------------------------
    complete_registration = {
        "CMEId": "CME_COMPLETE_SAMPLE_2026",
        "emailId": "dr.complete.sample@cmeplatform.com",
        "paymentDetails": [
            {
                "amount": 3825.0,  # 4500 minus 15% discount
                "date": now - timedelta(days=5),
                "status": "Confirmed",
                "modeOfPayment": "UPI",
                "transactionId": "TXN_UPI_COMPLETE_2026_998877"
            }
        ],
        "isCMEAttended": True,
        "certificateDetails": [
            {
                "certificateNumber": "CERT-2026-COMPLETE-CARDIO-101",
                "certificateName": "Masterclass Certificate of Interventional Cardiology & Heart Failure",
                "issuedDate": now - timedelta(days=1),
                "validTill": now + timedelta(days=365*5),
                "creditPoints": 8,
                "certificateUrl": "/Uploads/CME/CME_COMPLETE_SAMPLE_2026/dr.complete.sample@cmeplatform.com/CERT-2026-COMPLETE-CARDIO-101.pdf",
                "issuedBy": "Maharashtra Cardiology Association Accreditation Board",
                "attachments": [
                    {
                        "fileName": "advanced_cardiology_cme_certificate.pdf",
                        "fileUrl": "/Uploads/CME/CME_COMPLETE_SAMPLE_2026/dr.complete.sample@cmeplatform.com/advanced_cardiology_cme_certificate.pdf",
                        "fileType": ".pdf",
                        "fileSize": 1845900,
                        "uploadedOn": now - timedelta(days=1)
                    }
                ]
            }
        ],
        "createdBy": "dr.complete.sample@cmeplatform.com",
        "createdOn": now - timedelta(days=5),
        "updatedBy": "admin.complete.sample@cmeplatform.com",
        "updatedOn": now - timedelta(days=1)
    }

    regs_col.replace_one(
        {"CMEId": complete_registration["CMEId"], "emailId": complete_registration["emailId"]},
        complete_registration,
        upsert=True
    )
    print(f"[SUCCESS] Saved Complete Registration in MongoDB: {complete_registration['emailId']} -> {complete_registration['CMEId']}\n")

    print("=" * 80)
    print("[SUCCESS] COMPLETE SINGLE USER & CME DATASETS STORED SUCCESSFULLY IN MONGODB!")
    print("=" * 80)

if __name__ == "__main__":
    run_complete_dataset_seed()
