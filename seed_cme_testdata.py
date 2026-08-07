#!/usr/bin/env python3
"""
================================================================================
CME EVENT PLATFORM - AUTOMATED TEST DATA GENERATOR / SEEDER
================================================================================
This script connects to the CME MongoDB database and populates comprehensive,
rich, realistic test data across all collections:
  1. `users`            (Doctors, Organizers, Admin Accounts with complete profiles)
  2. `cmes`             (CME Events across multiple medical specialties with schedules, fees, speakers, payment details)
  3. `cme_registration` (Registrations linking Doctors to CMEs with payments, attendance, certificates, attachments)

Usage:
    python seed_cme_testdata.py [--clear] [--mongo-uri MONGO_URI] [--db DATABASE_NAME]

Options:
    --clear       Clears existing test records created by this automation prior to seeding.
    --mongo-uri   MongoDB Connection URI string (defaults to appsettings.json connection).
    --db          Target Database Name (defaults to 'CME').
================================================================================
"""

import sys
import os
import json
import argparse
from datetime import datetime, timedelta
try:
    from pymongo import MongoClient
    from bson import ObjectId
except ImportError:
    print("[ERROR] PyMongo is required. Run 'pip install pymongo dnspython' first.")
    sys.exit(1)

# Default MongoDB details from appsettings.json
DEFAULT_MONGO_URI = "mongodb+srv://cme:cme123@cluster0.seymihq.mongodb.net/?retryWrites=true&w=majority"
DEFAULT_DB_NAME = "CME"

def load_mongo_config():
    """Attempts to read connection settings from appsettings.json if present."""
    appsettings_path = os.path.join(os.path.dirname(__file__), "appsettings.json")
    if os.path.exists(appsettings_path):
        try:
            with open(appsettings_path, "r", encoding="utf-8") as f:
                config = json.load(f)
                mongo_cfg = config.get("MongoDb", {})
                uri = mongo_cfg.get("DefaultConnection", DEFAULT_MONGO_URI)
                db_name = mongo_cfg.get("DatabaseName", DEFAULT_DB_NAME)
                return uri, db_name
        except Exception as e:
            print(f"[WARNING] Could not parse appsettings.json: {e}")
    return DEFAULT_MONGO_URI, DEFAULT_DB_NAME

def get_current_utc():
    return datetime.utcnow()

# ==============================================================================
# DATA DEFINITIONS
# ==============================================================================

def generate_users_data():
    now = get_current_utc()
    users = [
        # --- 1. ADMIN USER ---
        {
            "Email": "admin.cme@cmeplatform.com",
            "Password": "AdminPassword2026!",
            "ResetPasswordToken": None,
            "IsActive": True,
            "Prefix": "Dr",
            "FirstName": "System",
            "LastName": "Administrator",
            "Mobile": "+919876543210",
            "UserRole": "Admin",
            "Organization": True,
            "Specialization": "Healthcare Administration",
            "HospitalOrClinic": "CME Central Directorate",
            "LicenseNumber": "ADMIN-LIC-001",
            "Experience": 15.0,
            "Education": "MD (Hospital Admin), MBBS",
            "HigherEducation": "PhD in Healthcare Management",
            "ProfessionalExperiences": [
                {
                    "Employer": "CME Central Directorate",
                    "StartDate": now - timedelta(days=365*10),
                    "EndDate": None,
                    "Designation": "Chief Administrator",
                    "Description": "Overseeing medical accreditation and national CME event operations."
                }
            ],
            "RegisteredEvents": 0,
            "TotalCreditPoints": 0,
            "Certificates": [],
            "OrganizationName": "National CME Accreditation Board",
            "PrimaryPhone": "+919876543210",
            "SecondaryPhone": "+919876543211",
            "Address": "Medical Council Bhavan, Sector 4",
            "City": "New Delhi",
            "State": "Delhi",
            "Country": "India",
            "ExecutiveMembers": [
                {
                    "FullName": "Dr. Ramesh Sharma",
                    "Designation": "Director of Medical Education",
                    "ContactNumber": "+919876543212"
                }
            ],
            "CreatedEvents": 5,
            "CreatedAt": now - timedelta(days=120),
            "CreatedBy": "System",
            "UpdatedAt": now - timedelta(days=5),
            "UpdatedBy": "admin.cme@cmeplatform.com"
        },
        
        # --- 2. DOCTOR USERS ---
        {
            "Email": "dr.arjun.mehta@cardiohealth.com",
            "Password": "DocP@ssword2026!",
            "ResetPasswordToken": None,
            "IsActive": True,
            "Prefix": "Dr",
            "FirstName": "Arjun",
            "LastName": "Mehta",
            "Mobile": "+919820011223",
            "UserRole": "Doctor",
            "Organization": False,
            "Specialization": "Cardiology",
            "HospitalOrClinic": "Asian Heart Institute & Research Center",
            "LicenseNumber": "MCI-2012-45890",
            "Experience": 14.0,
            "Education": "MBBS, MD (General Medicine)",
            "HigherEducation": "DM (Cardiology), FACC",
            "ProfessionalExperiences": [
                {
                    "Employer": "Asian Heart Institute",
                    "StartDate": now - timedelta(days=365*8),
                    "EndDate": None,
                    "Designation": "Senior Consultant Interventional Cardiologist",
                    "Description": "Specializing in complex coronary angioplasty and transcatheter valve replacement."
                },
                {
                    "Employer": "Lilavati Hospital",
                    "StartDate": now - timedelta(days=365*12),
                    "EndDate": now - timedelta(days=365*8),
                    "Designation": "Associate Professor Cardiology",
                    "Description": "Academic teaching and clinical cardiology practice."
                }
            ],
            "RegisteredEvents": 4,
            "TotalCreditPoints": 18,
            "Certificates": ["CERT-2026-CARDIO-001", "CERT-2026-NEURO-002"],
            "OrganizationName": "Cardio Care Specialists Clinic",
            "PrimaryPhone": "+919820011223",
            "SecondaryPhone": None,
            "Address": "Suite 402, Bandra Kurla Complex",
            "City": "Mumbai",
            "State": "Maharashtra",
            "Country": "India",
            "ExecutiveMembers": [],
            "CreatedEvents": 0,
            "CreatedAt": now - timedelta(days=90),
            "CreatedBy": "SelfRegistration",
            "UpdatedAt": now - timedelta(days=2),
            "UpdatedBy": "dr.arjun.mehta@cardiohealth.com"
        },
        {
            "Email": "dr.priya.sharma@neurolink.org",
            "Password": "DocP@ssword2026!",
            "ResetPasswordToken": None,
            "IsActive": True,
            "Prefix": "Dr",
            "FirstName": "Priya",
            "LastName": "Sharma",
            "Mobile": "+919871122334",
            "UserRole": "Doctor",
            "Organization": False,
            "Specialization": "Neurology",
            "HospitalOrClinic": "AIIMS Department of Neurosciences",
            "LicenseNumber": "DMC-2015-78901",
            "Experience": 11.0,
            "Education": "MBBS, MD (Medicine)",
            "HigherEducation": "DM (Neurology)",
            "ProfessionalExperiences": [
                {
                    "Employer": "AIIMS New Delhi",
                    "StartDate": now - timedelta(days=365*6),
                    "EndDate": None,
                    "Designation": "Additional Professor Neurology",
                    "Description": "Lead investigator in stroke management and neuro-immunology clinical trials."
                }
            ],
            "RegisteredEvents": 3,
            "TotalCreditPoints": 14,
            "Certificates": ["CERT-2026-NEURO-001"],
            "OrganizationName": "Neuro Neuroscience Institute",
            "PrimaryPhone": "+919871122334",
            "SecondaryPhone": None,
            "Address": "Ansari Nagar, AIIMS Campus",
            "City": "New Delhi",
            "State": "Delhi",
            "Country": "India",
            "ExecutiveMembers": [],
            "CreatedEvents": 0,
            "CreatedAt": now - timedelta(days=80),
            "CreatedBy": "SelfRegistration",
            "UpdatedAt": None,
            "UpdatedBy": None
        },
        {
            "Email": "dr.sunil.verma@pediatrics.org",
            "Password": "DocP@ssword2026!",
            "ResetPasswordToken": None,
            "IsActive": True,
            "Prefix": "Dr",
            "FirstName": "Sunil",
            "LastName": "Verma",
            "Mobile": "+919845098765",
            "UserRole": "Doctor",
            "Organization": False,
            "Specialization": "Pediatrics",
            "HospitalOrClinic": "Manipal Children's Super Specialty Hospital",
            "LicenseNumber": "KMC-2010-34567",
            "Experience": 16.0,
            "Education": "MBBS, DCH",
            "HigherEducation": "MD (Pediatrics), Fellowship Pediatric Cardiology",
            "ProfessionalExperiences": [
                {
                    "Employer": "Manipal Hospital",
                    "StartDate": now - timedelta(days=365*9),
                    "EndDate": None,
                    "Designation": "Head of Pediatric Intensive Care",
                    "Description": "Managing neonatal and pediatric critical care units."
                }
            ],
            "RegisteredEvents": 5,
            "TotalCreditPoints": 22,
            "Certificates": ["CERT-2026-PED-001", "CERT-2026-PED-002"],
            "OrganizationName": "Verma Child Clinic",
            "PrimaryPhone": "+919845098765",
            "SecondaryPhone": None,
            "Address": "HAL Airport Road, Kodihalli",
            "City": "Bengaluru",
            "State": "Karnataka",
            "Country": "India",
            "ExecutiveMembers": [],
            "CreatedEvents": 0,
            "CreatedAt": now - timedelta(days=70),
            "CreatedBy": "SelfRegistration",
            "UpdatedAt": None,
            "UpdatedBy": None
        },
        {
            "Email": "dr.ananya.deshmukh@onco.org",
            "Password": "DocP@ssword2026!",
            "ResetPasswordToken": None,
            "IsActive": True,
            "Prefix": "Dr",
            "FirstName": "Ananya",
            "LastName": "Deshmukh",
            "Mobile": "+919765432109",
            "UserRole": "Doctor",
            "Organization": False,
            "Specialization": "Oncology",
            "HospitalOrClinic": "Tata Memorial Hospital",
            "LicenseNumber": "MMC-2016-99123",
            "Experience": 10.0,
            "Education": "MBBS, MS (General Surgery)",
            "HigherEducation": "MCh (Surgical Oncology)",
            "ProfessionalExperiences": [
                {
                    "Employer": "Tata Memorial Center",
                    "StartDate": now - timedelta(days=365*5),
                    "EndDate": None,
                    "Designation": "Consultant Surgical Oncologist",
                    "Description": "Specializing in breast and gastrointestinal surgical oncology."
                }
            ],
            "RegisteredEvents": 2,
            "TotalCreditPoints": 10,
            "Certificates": ["CERT-2026-ONCO-001"],
            "OrganizationName": "Deshmukh Onco Care",
            "PrimaryPhone": "+919765432109",
            "SecondaryPhone": None,
            "Address": "Parel Hospital Complex",
            "City": "Mumbai",
            "State": "Maharashtra",
            "Country": "India",
            "ExecutiveMembers": [],
            "CreatedEvents": 0,
            "CreatedAt": now - timedelta(days=60),
            "CreatedBy": "SelfRegistration",
            "UpdatedAt": None,
            "UpdatedBy": None
        },

        # --- 3. ORGANIZER USERS ---
        {
            "Email": "info@indianmedicalassoc.org",
            "Password": "OrgP@ssword2026!",
            "ResetPasswordToken": None,
            "IsActive": True,
            "Prefix": "Mr",
            "FirstName": "IMA",
            "LastName": "Secretariat",
            "Mobile": "+911123370000",
            "UserRole": "Organizer",
            "Organization": True,
            "Specialization": "Medical Event Organization",
            "HospitalOrClinic": "IMA House National HQ",
            "LicenseNumber": "IMA-ORG-2026-01",
            "Experience": 25.0,
            "Education": "B.Sc, MBA (Event Management)",
            "HigherEducation": "Postgraduate Diploma in Healthcare Logistics",
            "ProfessionalExperiences": [],
            "RegisteredEvents": 0,
            "TotalCreditPoints": 0,
            "Certificates": [],
            "OrganizationName": "Indian Medical Association (IMA)",
            "PrimaryPhone": "+911123370000",
            "SecondaryPhone": "+911123370001",
            "Address": "IMA House, Indraprastha Marg",
            "City": "New Delhi",
            "State": "Delhi",
            "Country": "India",
            "ExecutiveMembers": [
                {
                    "FullName": "Dr. Sharad Kumar Agarwal",
                    "Designation": "National President",
                    "ContactNumber": "+919810012345"
                },
                {
                    "FullName": "Dr. Anilkumar J. Nayak",
                    "Designation": "Honorary Secretary General",
                    "ContactNumber": "+919825067890"
                }
            ],
            "CreatedEvents": 12,
            "CreatedAt": now - timedelta(days=150),
            "CreatedBy": "Admin",
            "UpdatedAt": now - timedelta(days=10),
            "UpdatedBy": "info@indianmedicalassoc.org"
        },
        {
            "Email": "events@cardiology-council.org",
            "Password": "OrgP@ssword2026!",
            "ResetPasswordToken": None,
            "IsActive": True,
            "Prefix": "Ms",
            "FirstName": "Cardiology",
            "LastName": "Council Secretariat",
            "Mobile": "+918023456789",
            "UserRole": "Organizer",
            "Organization": True,
            "Specialization": "Cardiovascular Education",
            "HospitalOrClinic": "National Heart Foundation Bhavan",
            "LicenseNumber": "CSI-ORG-2026-02",
            "Experience": 18.0,
            "Education": "M.Sc Medical Technology",
            "HigherEducation": "Certified CME Event Director",
            "ProfessionalExperiences": [],
            "RegisteredEvents": 0,
            "TotalCreditPoints": 0,
            "Certificates": [],
            "OrganizationName": "Cardiological Society of India (CSI)",
            "PrimaryPhone": "+918023456789",
            "SecondaryPhone": "+918023456790",
            "Address": "CSI House, Lavelle Road",
            "City": "Bengaluru",
            "State": "Karnataka",
            "Country": "India",
            "ExecutiveMembers": [
                {
                    "FullName": "Prof. Dr. K. Venugopal",
                    "Designation": "Academic Board Chairman",
                    "ContactNumber": "+919844011223"
                }
            ],
            "CreatedEvents": 8,
            "CreatedAt": now - timedelta(days=140),
            "CreatedBy": "Admin",
            "UpdatedAt": None,
            "UpdatedBy": None
        }
    ]
    return users


def generate_cmes_data():
    now = get_current_utc()
    cmes = [
        # --- CME EVENT 1: CARDIOLOGY ---
        {
            "CMEId": "CME_2026_CARDIO_01",
            "Title": "Annual International Conference on Interventional Cardiology 2026",
            "Description": "A premier 3-day international symposium focusing on cutting-edge transcatheter structural heart interventions, complex coronary lesion management, electrophysiology advancements, and AI in diagnostic cardiac imaging.",
            "Speciality": ["Cardiology", "Cardiothoracic Surgery", "Radiology"],
            "CMECategories": ["Conference", "Symposium", "Workshop"],
            "StartDate": now + timedelta(days=30),
            "EndDate": now + timedelta(days=32),
            "StartTime": "08:30 AM",
            "EndTime": "05:30 PM",
            "Location": {
                "Address": "J.W. Marriott Convention Center, Sahar Airport Road",
                "City": "Mumbai",
                "State": "Maharashtra",
                "Country": "India",
                "ZipCode": "400099"
            },
            "RegistrationFees": [
                {
                    "Category": "Consultant Doctor / Specialist",
                    "Price": 5000.0,
                    "Rule": "Early Bird Discount (15% off till 15 days prior)",
                    "DiscountPercent": 15.0
                },
                {
                    "Category": "Postgraduate Medical Student / Resident",
                    "Price": 2500.0,
                    "Rule": "Student ID Verification Required",
                    "DiscountPercent": 10.0
                },
                {
                    "Category": "International Delegate",
                    "Price": 12000.0,
                    "Rule": "Includes Gala Dinner & International Accreditation Pass",
                    "DiscountPercent": 0.0
                }
            ],
            "Credits": 8,
            "TotalSeats": 250,
            "RegisteredSeats": 2,
            "IsActive": True,
            "Schedule": [
                {
                    "Date": now + timedelta(days=30),
                    "StartTime": "09:00 AM",
                    "EndTime": "11:30 AM",
                    "Topics": "Keynote: Transcatheter Aortic Valve Implantation (TAVI) - Current Guidelines & Innovations",
                    "Speaker": [
                        {
                            "Prefix": "Dr",
                            "Name": "Prof. Ashok Seth",
                            "Speciality": "Interventional Cardiology",
                            "Designation": "Chairman Fortis Escorts Heart Institute",
                            "IsKeySpeaker": True,
                            "Details": "Pioneer in angioplasty with over 35 years of clinical practice.",
                            "ProfileImage": "https://images.unsplash.com/photo-1622253692010-333f2da6031d?auto=format&fit=crop&w=400&q=80"
                        }
                    ]
                },
                {
                    "Date": now + timedelta(days=31),
                    "StartTime": "01:30 PM",
                    "EndTime": "04:30 PM",
                    "Topics": "Live Operative Workshop: Complex Left Main Coronary Bifurcation Stenting",
                    "Speaker": [
                        {
                            "Prefix": "Dr",
                            "Name": "Arjun Mehta",
                            "Speciality": "Cardiology",
                            "Designation": "Senior Consultant Asian Heart Institute",
                            "IsKeySpeaker": True,
                            "Details": "Expert in IVUS-guided coronary interventions.",
                            "ProfileImage": "https://images.unsplash.com/photo-1537368910025-700350fe46c7?auto=format&fit=crop&w=400&q=80"
                        }
                    ]
                }
            ],
            "Organizer": {
                "Organization": "Cardiological Society of India (CSI)",
                "Email": "events@cardiology-council.org",
                "Phone": "+918023456789",
                "Website": "https://csiconference2026.org",
                "Committee": "Academic & Scientific Program Committee"
            },
            "Contact": {
                "Name": "Symposium Desk Help",
                "PhoneNumber": "+918023456790",
                "Email": "helpdesk@cardiology-council.org"
            },
            "PaymentDetails": {
                "AccountNumber": "99887766554433",
                "AccountName": "Cardiological Society of India Conference A/C",
                "IFSCCode": "HDFC0000123",
                "UPICode": "csiconference@hdfcbank"
            },
            "AdditionalInformation": [
                "Medical Council Accreditation Credits Approved.",
                "Complimentary high-tea and buffet lunch included for all registered delegates.",
                "E-Certificate of Participation issued upon 100% session attendance."
            ],
            "CME_BannerFlyerImageURL": "https://images.unsplash.com/photo-1576091160399-112ba8d25d1d?auto=format&fit=crop&w=1200&q=80"
        },

        # --- CME EVENT 2: NEUROLOGY ---
        {
            "CMEId": "CME_2026_NEURO_02",
            "Title": "National Masterclass on Stroke Management & Acute Neuro-Interventions",
            "Description": "An intensive 2-day CME program focused on hyperacute ischemic stroke management, mechanical thrombectomy protocols, neuro-ICU care, and post-stroke rehabilitation strategies.",
            "Speciality": ["Neurology", "Neurosurgery", "Emergency Medicine", "Critical Care"],
            "CMECategories": ["Masterclass", "Seminar", "Workshop"],
            "StartDate": now + timedelta(days=45),
            "EndDate": now + timedelta(days=46),
            "StartTime": "09:00 AM",
            "EndTime": "05:00 PM",
            "Location": {
                "Address": "AIIMS Auditorium Complex, Sri Aurobindo Marg",
                "City": "New Delhi",
                "State": "Delhi",
                "Country": "India",
                "ZipCode": "110029"
            },
            "RegistrationFees": [
                {
                    "Category": "Delegate Fee",
                    "Price": 3500.0,
                    "Rule": "Includes Course Handbook & Hands-on Simulation Pass",
                    "DiscountPercent": 10.0
                },
                {
                    "Category": "PG Trainee",
                    "Price": 1800.0,
                    "Rule": "Head of Department Recommendation Letter Needed",
                    "DiscountPercent": 15.0
                }
            ],
            "Credits": 6,
            "TotalSeats": 180,
            "RegisteredSeats": 2,
            "IsActive": True,
            "Schedule": [
                {
                    "Date": now + timedelta(days=45),
                    "StartTime": "09:30 AM",
                    "EndTime": "12:00 PM",
                    "Topics": "Session 1: Thrombolysis vs Mechanical Thrombectomy in Large Vessel Occlusion",
                    "Speaker": [
                        {
                            "Prefix": "Dr",
                            "Name": "Priya Sharma",
                            "Speciality": "Neurology",
                            "Designation": "Additional Professor AIIMS New Delhi",
                            "IsKeySpeaker": True,
                            "Details": "National stroke registry steering committee member.",
                            "ProfileImage": "https://images.unsplash.com/photo-1594824813566-78a99478f77d?auto=format&fit=crop&w=400&q=80"
                        }
                    ]
                }
            ],
            "Organizer": {
                "Organization": "Indian Academy of Neurology (IAN)",
                "Email": "info@indianmedicalassoc.org",
                "Phone": "+911123370000",
                "Website": "https://ianneurology.org",
                "Committee": "Stroke Education Taskforce"
            },
            "Contact": {
                "Name": "Delhi Neuro CME Secretariat",
                "PhoneNumber": "+911123370002",
                "Email": "cme@ianneurology.org"
            },
            "PaymentDetails": {
                "AccountNumber": "11223344556677",
                "AccountName": "Indian Academy of Neurology CME Account",
                "IFSCCode": "SBIN0001532",
                "UPICode": "ianneuro@sbi"
            },
            "AdditionalInformation": [
                "Hands-on mechanical thrombectomy simulator sessions available for first 50 registrations.",
                "Delhi Medical Council 6 CME credit hours certified."
            ],
            "CME_BannerFlyerImageURL": "https://images.unsplash.com/photo-1559757175-5700dde675bc?auto=format&fit=crop&w=1200&q=80"
        },

        # --- CME EVENT 3: PEDIATRICS ---
        {
            "CMEId": "CME_2026_PEDIATRIC_03",
            "Title": "Advances in Pediatric Critical Care & Neonatal Resuscitation 2026",
            "Description": "Comprehensive updates on neonatal mechanical ventilation, pediatric sepsis management, fluid resuscitation, and emergency point-of-care ultrasound (POCUS) in pediatric ICU.",
            "Speciality": ["Pediatrics", "Neonatology", "Pediatric Surgery"],
            "CMECategories": ["Symposium", "Workshop"],
            "StartDate": now + timedelta(days=60),
            "EndDate": now + timedelta(days=61),
            "StartTime": "09:00 AM",
            "EndTime": "04:30 PM",
            "Location": {
                "Address": "Nimhans Convention Hall, Hosur Road",
                "City": "Bengaluru",
                "State": "Karnataka",
                "Country": "India",
                "ZipCode": "560029"
            },
            "RegistrationFees": [
                {
                    "Category": "Pediatrician / Neonatologist",
                    "Price": 4000.0,
                    "Rule": "Includes Workshop Kit",
                    "DiscountPercent": 10.0
                }
            ],
            "Credits": 6,
            "TotalSeats": 150,
            "RegisteredSeats": 1,
            "IsActive": True,
            "Schedule": [
                {
                    "Date": now + timedelta(days=60),
                    "StartTime": "10:00 AM",
                    "EndTime": "01:00 PM",
                    "Topics": "Pediatric Septic Shock Protocols & Hemodynamic Monitoring",
                    "Speaker": [
                        {
                            "Prefix": "Dr",
                            "Name": "Sunil Verma",
                            "Speciality": "Pediatrics",
                            "Designation": "Head PICU Manipal Hospital",
                            "IsKeySpeaker": True,
                            "Details": "Pioneer in pediatric mechanical ventilation protocols.",
                            "ProfileImage": "https://images.unsplash.com/photo-1612349317150-e413f6a5b16d?auto=format&fit=crop&w=400&q=80"
                        }
                    ]
                }
            ],
            "Organizer": {
                "Organization": "Indian Academy of Pediatrics (IAP)",
                "Email": "info@indianmedicalassoc.org",
                "Phone": "+911123370000",
                "Website": "https://iapindia.org",
                "Committee": "Intensive Care Chapter"
            },
            "Contact": {
                "Name": "IAP Karnataka Chapter Secretariat",
                "PhoneNumber": "+918023456799",
                "Email": "iapkarnataka@gmail.com"
            },
            "PaymentDetails": {
                "AccountNumber": "44332211009988",
                "AccountName": "IAP Pediatric CME Fund",
                "IFSCCode": "ICIC0000456",
                "UPICode": "iapcme@icici"
            },
            "AdditionalInformation": [
                "Karnataka Medical Council (KMC) accreditation applied.",
                "Simulation-based training stations."
            ],
            "CME_BannerFlyerImageURL": "https://images.unsplash.com/photo-1584515979956-d9f6e5d09982?auto=format&fit=crop&w=1200&q=80"
        },

        # --- CME EVENT 4: ONCOLOGY ---
        {
            "CMEId": "CME_2026_ONCO_04",
            "Title": "Recent Breakthroughs in Precision Surgical Oncology & Immunotherapy",
            "Description": "Expert panel discussions, multidisciplinary tumor board case analyses, and robotic surgery demonstrations for gastrointestinal, breast, and thoracic malignancies.",
            "Speciality": ["Oncology", "Surgical Oncology", "Pathology", "Radiotherapy"],
            "CMECategories": ["Conference", "Masterclass"],
            "StartDate": now + timedelta(days=75),
            "EndDate": now + timedelta(days=77),
            "StartTime": "08:30 AM",
            "EndTime": "06:00 PM",
            "Location": {
                "Address": "Renaissance Convention Hotel, Powai",
                "City": "Mumbai",
                "State": "Maharashtra",
                "Country": "India",
                "ZipCode": "400087"
            },
            "RegistrationFees": [
                {
                    "Category": "Oncologist / Surgeon",
                    "Price": 6000.0,
                    "Rule": "Includes Multidisciplinary Workshop Pass",
                    "DiscountPercent": 12.0
                }
            ],
            "Credits": 10,
            "TotalSeats": 200,
            "RegisteredSeats": 1,
            "IsActive": True,
            "Schedule": [
                {
                    "Date": now + timedelta(days=75),
                    "StartTime": "09:00 AM",
                    "EndTime": "11:30 AM",
                    "Topics": "Robotic Minimal Access Gastrointestinal Oncological Resections",
                    "Speaker": [
                        {
                            "Prefix": "Dr",
                            "Name": "Ananya Deshmukh",
                            "Speciality": "Oncology",
                            "Designation": "Consultant Surgical Oncologist Tata Memorial",
                            "IsKeySpeaker": True,
                            "Details": "Specialist in minimally invasive tumor resections.",
                            "ProfileImage": "https://images.unsplash.com/photo-1559839734-2b71ea197ec2?auto=format&fit=crop&w=400&q=80"
                        }
                    ]
                }
            ],
            "Organizer": {
                "Organization": "Indian Association of Surgical Oncology (IASO)",
                "Email": "info@indianmedicalassoc.org",
                "Phone": "+911123370000",
                "Website": "https://iaso-oncology.org",
                "Committee": "Scientific Advisory Board"
            },
            "Contact": {
                "Name": "Onco CME Helpdesk",
                "PhoneNumber": "+912224177000",
                "Email": "oncocme@tmc.gov.in"
            },
            "PaymentDetails": {
                "AccountNumber": "55667788990011",
                "AccountName": "IASO National Oncology CME",
                "IFSCCode": "AXIS0000789",
                "UPICode": "iasoonco@axisbank"
            },
            "AdditionalInformation": [
                "MMC 10 CME Credit Points Certified.",
                "Live stream access available for registered virtual delegates."
            ],
            "CME_BannerFlyerImageURL": "https://images.unsplash.com/photo-1579684385127-1ef15d508118?auto=format&fit=crop&w=1200&q=80"
        }
    ]
    return cmes


def generate_registrations_data():
    now = get_current_utc()
    registrations = [
        # --- REGISTRATION 1: Dr. Arjun Mehta -> CME_2026_NEURO_02 ---
        {
            "CMEId": "CME_2026_NEURO_02",
            "emailId": "dr.arjun.mehta@cardiohealth.com",
            "paymentDetails": [
                {
                    "amount": 3150.0,  # 3500 minus 10% early bird
                    "date": now - timedelta(days=15),
                    "status": "Confirmed",
                    "modeOfPayment": "NetBanking",
                    "transactionId": "TXN_2026_NEURO_1001"
                }
            ],
            "isCMEAttended": True,
            "certificateDetails": [
                {
                    "certificateNumber": "CERT-2026-NEURO-001",
                    "certificateName": "National Masterclass Certificate of Stroke Management",
                    "issuedDate": now - timedelta(days=1),
                    "validTill": now + timedelta(days=365*5),
                    "creditPoints": 6,
                    "certificateUrl": "/Uploads/CME/CME_2026_NEURO_02/dr.arjun.mehta@cardiohealth.com/CERT-2026-NEURO-001.pdf",
                    "issuedBy": "Indian Academy of Neurology Academic Board",
                    "attachments": [
                        {
                            "fileName": "stroke_masterclass_certificate.pdf",
                            "fileUrl": "/Uploads/CME/CME_2026_NEURO_02/dr.arjun.mehta@cardiohealth.com/stroke_masterclass_certificate.pdf",
                            "fileType": ".pdf",
                            "fileSize": 1458920,
                            "uploadedOn": now - timedelta(days=1)
                        }
                    ]
                }
            ],
            "createdBy": "dr.arjun.mehta@cardiohealth.com",
            "createdOn": now - timedelta(days=15),
            "updatedBy": "Admin",
            "updatedOn": now - timedelta(days=1)
        },

        # --- REGISTRATION 2: Dr. Priya Sharma -> CME_2026_CARDIO_01 ---
        {
            "CMEId": "CME_2026_CARDIO_01",
            "emailId": "dr.priya.sharma@neurolink.org",
            "paymentDetails": [
                {
                    "amount": 4250.0,
                    "date": now - timedelta(days=12),
                    "status": "Confirmed",
                    "modeOfPayment": "UPI",
                    "transactionId": "TXN_2026_CARDIO_1002"
                }
            ],
            "isCMEAttended": True,
            "certificateDetails": [
                {
                    "certificateNumber": "CERT-2026-CARDIO-001",
                    "certificateName": "Interventional Cardiology Conference Academic Credit Pass",
                    "issuedDate": now - timedelta(days=2),
                    "validTill": now + timedelta(days=365*5),
                    "creditPoints": 8,
                    "certificateUrl": "/Uploads/CME/CME_2026_CARDIO_01/dr.priya.sharma@neurolink.org/CERT-2026-CARDIO-001.pdf",
                    "issuedBy": "Cardiological Society of India",
                    "attachments": [
                        {
                            "fileName": "cardio_conference_credit_cert.pdf",
                            "fileUrl": "/Uploads/CME/CME_2026_CARDIO_01/dr.priya.sharma@neurolink.org/cardio_conference_credit_cert.pdf",
                            "fileType": ".pdf",
                            "fileSize": 2104500,
                            "uploadedOn": now - timedelta(days=2)
                        }
                    ]
                }
            ],
            "createdBy": "dr.priya.sharma@neurolink.org",
            "createdOn": now - timedelta(days=12),
            "updatedBy": "Admin",
            "updatedOn": now - timedelta(days=2)
        },

        # --- REGISTRATION 3: Dr. Sunil Verma -> CME_2026_CARDIO_01 ---
        {
            "CMEId": "CME_2026_CARDIO_01",
            "emailId": "dr.sunil.verma@pediatrics.org",
            "paymentDetails": [
                {
                    "amount": 4250.0,
                    "date": now - timedelta(days=10),
                    "status": "Confirmed",
                    "modeOfPayment": "CreditCard",
                    "transactionId": "TXN_2026_CARDIO_1003"
                }
            ],
            "isCMEAttended": False,
            "certificateDetails": [],
            "createdBy": "dr.sunil.verma@pediatrics.org",
            "createdOn": now - timedelta(days=10),
            "updatedBy": None,
            "updatedOn": None
        },

        # --- REGISTRATION 4: Dr. Ananya Deshmukh -> CME_2026_PEDIATRIC_03 ---
        {
            "CMEId": "CME_2026_PEDIATRIC_03",
            "emailId": "dr.ananya.deshmukh@onco.org",
            "paymentDetails": [
                {
                    "amount": 3600.0,
                    "date": now - timedelta(days=8),
                    "status": "Confirmed",
                    "modeOfPayment": "UPI",
                    "transactionId": "TXN_2026_PED_1004"
                }
            ],
            "isCMEAttended": False,
            "certificateDetails": [],
            "createdBy": "dr.ananya.deshmukh@onco.org",
            "createdOn": now - timedelta(days=8),
            "updatedBy": None,
            "updatedOn": None
        },

        # --- REGISTRATION 5: Dr. Arjun Mehta -> CME_2026_ONCO_04 ---
        {
            "CMEId": "CME_2026_ONCO_04",
            "emailId": "dr.arjun.mehta@cardiohealth.com",
            "paymentDetails": [
                {
                    "amount": 5280.0,
                    "date": now - timedelta(days=5),
                    "status": "Confirmed",
                    "modeOfPayment": "NetBanking",
                    "transactionId": "TXN_2026_ONCO_1005"
                }
            ],
            "isCMEAttended": False,
            "certificateDetails": [],
            "createdBy": "dr.arjun.mehta@cardiohealth.com",
            "createdOn": now - timedelta(days=5),
            "updatedBy": None,
            "updatedOn": None
        }
    ]
    return registrations


# ==============================================================================
# SEEDING EXECUTION LOGIC
# ==============================================================================

def run_seed_automation(mongo_uri=None, db_name=None, clear_first=False):
    """Connects to MongoDB and populates all test collections."""
    if not mongo_uri or not db_name:
        conf_uri, conf_db = load_mongo_config()
        mongo_uri = mongo_uri or conf_uri
        db_name = db_name or conf_db

    print("=" * 80)
    print(f"[INFO] CME AUTOMATED TEST DATA SEEDER")
    print(f"   Target Database : {db_name}")
    print(f"   Connection URI  : {mongo_uri[:35]}...")
    print("=" * 80)

    try:
        client = MongoClient(mongo_uri, serverSelectionTimeoutMS=10000)
        db = client[db_name]

        # Verify connection
        client.admin.command('ping')
        print("[SUCCESS] MongoDB connection established successfully!\n")
    except Exception as e:
        print(f"[ERROR] Could not connect to MongoDB: {e}")
        sys.exit(1)

    users_col = db["users"]
    cmes_col = db["cmes"]
    regs_col = db["cme_registration"]

    if clear_first:
        print("[ACTION] Clearing existing seeded test records...")
        users_col.delete_many({"Email": {"$in": [
            "admin.cme@cmeplatform.com",
            "dr.arjun.mehta@cardiohealth.com",
            "dr.priya.sharma@neurolink.org",
            "dr.sunil.verma@pediatrics.org",
            "dr.ananya.deshmukh@onco.org",
            "info@indianmedicalassoc.org",
            "events@cardiology-council.org"
        ]}})
        cmes_col.delete_many({"CMEId": {"$in": [
            "CME_2026_CARDIO_01",
            "CME_2026_NEURO_02",
            "CME_2026_PEDIATRIC_03",
            "CME_2026_ONCO_04"
        ]}})
        regs_col.delete_many({"CMEId": {"$in": [
            "CME_2026_CARDIO_01",
            "CME_2026_NEURO_02",
            "CME_2026_PEDIATRIC_03",
            "CME_2026_ONCO_04"
        ]}})
        print("   Cleared prior test data successfully.\n")

    # --------------------------------------------------------------------------
    # 1. SEED USERS
    # --------------------------------------------------------------------------
    print("[STEP 1/3] Processing `users` collection...")
    users_data = generate_users_data()
    inserted_users = 0
    updated_users = 0

    for user in users_data:
        email = user["Email"]
        existing = users_col.find_one({"Email": email})
        if existing:
            users_col.replace_one({"Email": email}, user)
            updated_users += 1
            print(f"   [UPDATE] Updated existing User: {email} ({user['UserRole']})")
        else:
            users_col.insert_one(user)
            inserted_users += 1
            print(f"   [INSERT] Inserted new User: {email} ({user['UserRole']})")

    print(f"   -> Users Summary: {inserted_users} inserted, {updated_users} updated. (Total in Collection: {users_col.count_documents({})})\n")

    # --------------------------------------------------------------------------
    # 2. SEED CMES
    # --------------------------------------------------------------------------
    print("[STEP 2/3] Processing `cmes` collection...")
    cmes_data = generate_cmes_data()
    inserted_cmes = 0
    updated_cmes = 0

    for cme in cmes_data:
        cme_id = cme["CMEId"]
        existing = cmes_col.find_one({"CMEId": cme_id})
        if existing:
            cmes_col.replace_one({"CMEId": cme_id}, cme)
            updated_cmes += 1
            print(f"   [UPDATE] Updated existing CME: {cme_id} - '{cme['Title'][:45]}...'")
        else:
            cmes_col.insert_one(cme)
            inserted_cmes += 1
            print(f"   [INSERT] Inserted new CME: {cme_id} - '{cme['Title'][:45]}...'")

    print(f"   -> CMEs Summary: {inserted_cmes} inserted, {updated_cmes} updated. (Total in Collection: {cmes_col.count_documents({})})\n")

    # --------------------------------------------------------------------------
    # 3. SEED CME REGISTRATIONS
    # --------------------------------------------------------------------------
    print("[STEP 3/3] Processing `cme_registration` collection...")
    regs_data = generate_registrations_data()
    inserted_regs = 0
    updated_regs = 0

    for reg in regs_data:
        cme_id = reg["CMEId"]
        email_id = reg["emailId"]
        existing = regs_col.find_one({"CMEId": cme_id, "emailId": email_id})
        if existing:
            regs_col.replace_one({"CMEId": cme_id, "emailId": email_id}, reg)
            updated_regs += 1
            print(f"   [UPDATE] Updated Registration: {email_id} -> {cme_id}")
        else:
            regs_col.insert_one(reg)
            inserted_regs += 1
            print(f"   [INSERT] Inserted Registration: {email_id} -> {cme_id}")

    print(f"   -> Registrations Summary: {inserted_regs} inserted, {updated_regs} updated. (Total in Collection: {regs_col.count_documents({})})\n")

    print("=" * 80)
    print("[SUCCESS] ALL CME COLLECTIONS AUTOMATICALLY POPULATED WITH RICH TEST DATA!")
    print("=" * 80)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description="Populate test data into all CME MongoDB collections.")
    parser.add_argument("--clear", action="store_true", help="Clear test records before seeding.")
    parser.add_argument("--mongo-uri", type=str, default=None, help="Custom MongoDB Connection URI.")
    parser.add_argument("--db", type=str, default=None, help="Target Database Name.")

    args = parser.parse_args()
    run_seed_automation(mongo_uri=args.mongo_uri, db_name=args.db, clear_first=args.clear)
