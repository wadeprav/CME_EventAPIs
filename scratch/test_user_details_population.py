import requests
import json
import pymongo

mongo_client = pymongo.MongoClient("mongodb://localhost:27017")
db = mongo_client["CMEDb"]

# Check registration for textramesh@gmail.com or any sample registration
reg = db["cme_registration"].find_one({"cmeId": "IAP0090"})
if not reg:
    reg = db["cme_registration"].find_one({})

print("Sample Registration in MongoDB:")
print("CMEId:", reg.get("cmeId"))
print("EmailId:", reg.get("emailId"))

# Check user profile for this email
user = db["users"].find_one({"email": reg.get("emailId")})
print("User profile found in MongoDB users collection:", user.get("prefix") if user else None, user.get("firstName") if user else None, user.get("lastName") if user else None, user.get("mobile") if user else None)
