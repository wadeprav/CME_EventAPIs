import axiosInstance from "./axiosinstance";

export async function fetchUpcomingEvents(startDateFrom) {
  try {
    const response = await axiosInstance.get("/api/CME/cme", {
      params: { startDateFrom } 
    });
    const result = Array.isArray(response.data)
      ? response.data
      : response.data?.events || [];
    // If the server responds but returns an empty list (no upcoming events),
    // fall back to sample data so the UI always has something to show.
    return result.length > 0 ? result : sampleEvents.map(e => ({ ...e, _isSampleData: true }));
  } catch (err) {
    console.warn("Fetching events failed, using sample data", err);
    return sampleEvents.map(e => ({ ...e, _isSampleData: true }));
  }
}

export async function fetchEventStats() {
  try {
    // Use same axios instance
    const { data } = await axiosInstance.get("/events/stats");
    return data;
  } catch (err) {
    console.warn("Fetching event stats failed, using fallback", err);
    return { totalEvents: 6, registered: 0, upcoming: 6 };
  }
}

/* --- sample fallback data (8 events covering varied specialties, formats, and fee types) --- */
const sampleEvents = [
  {
    id: "694b8176e05d2e916a74a583",
    cmeId: "CME-2025-001",
    title: "Advanced Cardiology Update 2025",
    description: "Latest advancements and clinical practices in cardiology, covering interventional techniques, heart failure management, and preventive strategies.",
    speciality: ["Cardiology"],
    cmeCategories: ["Clinical Update", "Workshop"],
    startDate: "2027-09-10T09:00:00Z",
    endDate: "2027-09-12T17:00:00Z",
    startTime: "09:00 AM",
    endTime: "05:00 PM",
    location: { address: "123 Medical Plaza", city: "Mumbai", state: "Maharashtra", country: "India", zipCode: "400001" },
    registrationFees: [{ category: "Doctor", price: 5000, rule: "Early Bird", discountPercent: 10 }],
    credits: 12,
    totalSeats: 300,
    registeredSeats: 240,
    isActive: true,
    schedule: [
      { date: "2027-09-10T00:00:00Z", time: "10:00 AM - 11:30 AM", topics: "Interventional Cardiology Trends" },
      { date: "2027-09-11T00:00:00Z", time: "09:00 AM - 10:30 AM", topics: "Heart Failure Management" },
    ],
    speakers: [
      { name: "Dr. Rajesh Mehta", speciality: "Cardiology", designation: "Senior Consultant", isKeySpeaker: true, details: "20+ years in interventional cardiology.", profileImage: "" },
      { name: "Dr. Sunita Rao", speciality: "Cardiology", designation: "Associate Professor", isKeySpeaker: false, details: "Expert in preventive cardiology.", profileImage: "" },
    ],
    organizer: { organization: "Indian Heart Association", email: "info@iha.org", phone: "+91-9876543210", website: "https://iha.org", committee: "Scientific Committee" },
    contact: { name: "Amit Sharma", phoneNumber: "+91-9123456789", email: "amit.sharma@iha.org" },
    paymentDetails: { accountNumber: "123456789012", accountName: "Indian Heart Association", ifscCode: "SBIN0000123", upiCode: "iha@upi", date: "2027-07-01T00:00:00Z" },
    additionalInformation: ["Certificate will be provided", "Lunch included", "CME credit letter issued"],
  },
  {
    id: "694b818be05d2e916a74a584",
    cmeId: "CME-2025-014",
    title: "Digital Healthcare & AI Symposium",
    description: "Exploring AI, ML, and digital transformation in healthcare — from imaging diagnostics to clinical decision support and hospital automation.",
    speciality: ["Healthcare IT", "Radiology"],
    cmeCategories: ["Technology", "Conference"],
    startDate: "2027-10-20T10:00:00Z",
    endDate: "2027-10-21T16:00:00Z",
    startTime: "10:00 AM",
    endTime: "04:00 PM",
    location: { address: "Tech Convention Center", city: "Bengaluru", state: "Karnataka", country: "India", zipCode: "560001" },
    registrationFees: [
      { category: "Student", price: 1500, rule: "Standard", discountPercent: 0 },
      { category: "Professional", price: 4000, rule: "Group Registration", discountPercent: 15 },
    ],
    credits: 8,
    totalSeats: 500,
    registeredSeats: 312,
    isActive: true,
    schedule: [
      { date: "2027-10-20T00:00:00Z", time: "11:00 AM - 12:30 PM", topics: "AI in Medical Imaging" },
      { date: "2027-10-21T00:00:00Z", time: "10:00 AM - 11:30 AM", topics: "Clinical Decision Support Systems" },
    ],
    speakers: [
      { name: "Dr. Neha Kulkarni", speciality: "Radiology", designation: "AI Research Lead", isKeySpeaker: true, details: "Expert in AI-based diagnostic systems.", profileImage: "" },
      { name: "Mr. Arjun Patel", speciality: "Healthcare IT", designation: "CTO, HealthTech Innovators", isKeySpeaker: false, details: "Product leader in hospital automation.", profileImage: "" },
    ],
    organizer: { organization: "HealthTech Innovators", email: "contact@healthtech.io", phone: "+91-9988776655", website: "https://healthtech.io", committee: "Organizing Committee" },
    contact: { name: "Rohit Verma", phoneNumber: "+91-9012345678", email: "rohit@healthtech.io" },
    paymentDetails: { accountNumber: "987654321098", accountName: "HealthTech Innovators Pvt Ltd", ifscCode: "HDFC0000456", upiCode: "healthtech@upi", date: "2027-08-01T00:00:00Z" },
    additionalInformation: ["Hands-on workshops", "Networking dinner on Day 1", "USB with resources provided"],
  },
  {
    id: "694b8200e05d2e916a74a585",
    cmeId: "CME-2025-022",
    title: "Pediatric Infectious Diseases — Current Evidence",
    description: "A focused workshop on the latest evidence-based management of pediatric infections including sepsis, respiratory viruses, and antimicrobial stewardship.",
    speciality: ["Pediatrics"],
    cmeCategories: ["Workshop", "Clinical Update"],
    startDate: "2027-11-05T09:00:00Z",
    endDate: "2027-11-05T17:00:00Z",
    startTime: "09:00 AM",
    endTime: "05:00 PM",
    location: { address: "JIPMER Conference Hall", city: "Puducherry", state: "Puducherry", country: "India", zipCode: "605006" },
    registrationFees: [
      { category: "Doctor", price: 2000, rule: "Standard", discountPercent: 0 },
      { category: "Student", price: 0, rule: "Free for residents", discountPercent: 0 },
    ],
    credits: 6,
    totalSeats: 150,
    registeredSeats: 89,
    isActive: true,
    schedule: [
      { date: "2027-11-05T00:00:00Z", time: "09:00 AM - 10:30 AM", topics: "Pediatric Sepsis — New Surviving Sepsis Guidelines" },
      { date: "2027-11-05T00:00:00Z", time: "11:00 AM - 01:00 PM", topics: "Antimicrobial Stewardship in Children" },
    ],
    speakers: [
      { name: "Dr. Meera Nair", speciality: "Pediatrics", designation: "Senior Resident, JIPMER", isKeySpeaker: true, details: "Neonatal and pediatric infectious disease specialist.", profileImage: "" },
    ],
    organizer: { organization: "Indian Academy of Pediatrics – Puducherry", email: "iap@puducherry.org", phone: "+91-9445001122", website: "https://iap-pondicherry.org", committee: "Academic Committee" },
    contact: { name: "Dr. Sudha Iyer", phoneNumber: "+91-9445001122", email: "sudha@iap-pondicherry.org" },
    paymentDetails: { accountNumber: "001100220033", accountName: "IAP Puducherry", ifscCode: "CNRB0000001", upiCode: "iappondy@upi", date: "2027-09-01T00:00:00Z" },
    additionalInformation: ["Free for MD/DNB residents", "Certificate issued", "Case-based discussions included"],
  },
  {
    id: "694b8210e05d2e916a74a586",
    cmeId: "CME-2025-031",
    title: "Neurology Master Class 2025",
    description: "Comprehensive master class covering recent advances in stroke management, epilepsy treatment protocols, and neurodegenerative disease management.",
    speciality: ["Neurology"],
    cmeCategories: ["Seminar", "Clinical Update"],
    startDate: "2027-11-18T09:00:00Z",
    endDate: "2027-11-19T17:00:00Z",
    startTime: "09:00 AM",
    endTime: "05:00 PM",
    location: { address: "NIMHANS Auditorium", city: "Bengaluru", state: "Karnataka", country: "India", zipCode: "560029" },
    registrationFees: [{ category: "Doctor", price: 6000, rule: "Standard", discountPercent: 0 }],
    credits: 14,
    totalSeats: 200,
    registeredSeats: 175,
    isActive: true,
    schedule: [
      { date: "2027-11-18T00:00:00Z", time: "09:30 AM - 11:00 AM", topics: "Acute Stroke — tPA and Thrombectomy Updates" },
      { date: "2027-11-19T00:00:00Z", time: "09:00 AM - 11:00 AM", topics: "Epilepsy Management — New AEDs" },
    ],
    speakers: [
      { name: "Dr. Vikram Joshi", speciality: "Neurology", designation: "Professor & HOD, NIMHANS", isKeySpeaker: true, details: "30 years in stroke neurology.", profileImage: "" },
    ],
    organizer: { organization: "Indian Academy of Neurology", email: "ian@neurology.in", phone: "+91-8012300099", website: "https://indianacademyneurology.org", committee: "CME Committee" },
    contact: { name: "Ms. Preethi Kumar", phoneNumber: "+91-8012300099", email: "preethi@ian.org" },
    paymentDetails: { accountNumber: "112233445566", accountName: "Indian Academy of Neurology", ifscCode: "ICIC0000111", upiCode: "ian@icici", date: "2027-09-15T00:00:00Z" },
    additionalInformation: ["Lunch and tea breaks provided", "Hands-on simulation included"],
  },
  {
    id: "694b8220e05d2e916a74a587",
    cmeId: "CME-2025-039",
    title: "Diabetes & Endocrinology Update",
    description: "Practical updates on diabetes management, GLP-1 receptor agonists, thyroid disorders, and adrenal diseases from leading endocrinologists.",
    speciality: ["Endocrinology"],
    cmeCategories: ["Conference", "Clinical Update"],
    startDate: "2027-12-06T10:00:00Z",
    endDate: "2027-12-07T16:00:00Z",
    startTime: "10:00 AM",
    endTime: "04:00 PM",
    location: { address: "Hyatt Regency, Anna Salai", city: "Chennai", state: "Tamil Nadu", country: "India", zipCode: "600002" },
    registrationFees: [{ category: "Doctor", price: 4500, rule: "Early Bird", discountPercent: 5 }],
    credits: 10,
    totalSeats: 400,
    registeredSeats: 110,
    isActive: true,
    schedule: [
      { date: "2027-12-06T00:00:00Z", time: "10:30 AM - 12:00 PM", topics: "GLP-1 Agonists and Weight Management" },
      { date: "2027-12-07T00:00:00Z", time: "10:00 AM - 11:30 AM", topics: "Thyroid Nodule Evaluation" },
    ],
    speakers: [
      { name: "Dr. Anitha Krishnaswamy", speciality: "Endocrinology", designation: "Consultant Endocrinologist, Apollo Chennai", isKeySpeaker: true, details: "Expert in diabetes technology and obesity medicine.", profileImage: "" },
    ],
    organizer: { organization: "Endocrine Society of India", email: "esi@endocrineindia.org", phone: "+91-9445200300", website: "https://endocrineindia.org", committee: "Scientific Committee" },
    contact: { name: "Mr. Raghu Srinivasan", phoneNumber: "+91-9445200300", email: "raghu@esi.org" },
    paymentDetails: { accountNumber: "223344556677", accountName: "Endocrine Society of India", ifscCode: "HDFC0001234", upiCode: "esi@hdfc", date: "2027-10-01T00:00:00Z" },
    additionalInformation: ["Gala dinner on Day 1", "Post-conference workshop on continuous glucose monitoring"],
  },
  {
    id: "694b8230e05d2e916a74a588",
    cmeId: "CME-2025-045",
    title: "Orthopedic Trauma Symposium",
    description: "Advanced techniques in fracture management, joint replacement, and sports injuries — featuring live surgical demonstrations and case presentations.",
    speciality: ["Orthopedics"],
    cmeCategories: ["Workshop", "Conference"],
    startDate: "2027-12-15T08:00:00Z",
    endDate: "2027-12-16T17:00:00Z",
    startTime: "08:00 AM",
    endTime: "05:00 PM",
    location: { address: "All India Institute of Medical Sciences", city: "New Delhi", state: "Delhi", country: "India", zipCode: "110029" },
    registrationFees: [{ category: "Doctor", price: 7500, rule: "Standard", discountPercent: 0 }],
    credits: 16,
    totalSeats: 120,
    registeredSeats: 118,
    isActive: true,
    schedule: [
      { date: "2027-12-15T00:00:00Z", time: "08:30 AM - 10:30 AM", topics: "Polytrauma Management — Modern Concepts" },
      { date: "2027-12-16T00:00:00Z", time: "09:00 AM - 12:00 PM", topics: "Live Surgery: Total Knee Replacement" },
    ],
    speakers: [
      { name: "Dr. Kapil Batra", speciality: "Orthopedics", designation: "Professor, AIIMS Delhi", isKeySpeaker: true, details: "Pioneer in minimally invasive joint replacement.", profileImage: "" },
    ],
    organizer: { organization: "Indian Orthopaedic Association", email: "ioa@orthoindia.org", phone: "+91-9810001111", website: "https://orthoindia.org", committee: "Academic Committee" },
    contact: { name: "Dr. Renu Gupta", phoneNumber: "+91-9810001111", email: "renu.gupta@ioa.org" },
    paymentDetails: { accountNumber: "334455667788", accountName: "Indian Orthopaedic Association", ifscCode: "SBIN0001001", upiCode: "ioa@sbi", date: "2027-10-15T00:00:00Z" },
    additionalInformation: ["Surgical simulation lab access", "Limited seats — register early", "Accommodation assistance available"],
  },
  {
    id: "694b8240e05d2e916a74a589",
    cmeId: "CME-2025-052",
    title: "General Medicine Bootcamp — Free CME",
    description: "A free all-day CME bootcamp for general practitioners covering common clinical scenarios, drug updates, and national health programme updates.",
    speciality: ["General Medicine"],
    cmeCategories: ["Seminar"],
    startDate: "2027-01-10T09:00:00Z",
    endDate: "2027-01-10T17:00:00Z",
    startTime: "09:00 AM",
    endTime: "05:00 PM",
    location: { address: "Gandhi Medical College Auditorium", city: "Bhopal", state: "Madhya Pradesh", country: "India", zipCode: "462001" },
    registrationFees: [{ category: "Doctor", price: 0, rule: "Free", discountPercent: 0 }],
    credits: 8,
    totalSeats: 600,
    registeredSeats: 210,
    isActive: true,
    schedule: [
      { date: "2027-01-10T00:00:00Z", time: "09:30 AM - 11:00 AM", topics: "Rational Drug Use in Primary Care" },
      { date: "2027-01-10T00:00:00Z", time: "02:00 PM - 04:00 PM", topics: "TB Elimination and Ayushman Bharat Updates" },
    ],
    speakers: [
      { name: "Dr. Ramesh Kulkarni", speciality: "General Medicine", designation: "Director, MedEd India", isKeySpeaker: true, details: "Medical educator with 18 years experience.", profileImage: "" },
    ],
    organizer: { organization: "MedEd India Pvt. Ltd.", email: "organizer@cme.dev", phone: "+91-9123456780", website: "https://mededindia.org", committee: "Organizing Committee" },
    contact: { name: "Dr. Ramesh Kulkarni", phoneNumber: "+91-9123456780", email: "organizer@cme.dev" },
    paymentDetails: { accountNumber: "", accountName: "", ifscCode: "", upiCode: "", date: "" },
    additionalInformation: ["Free registration — no fee", "Lunch provided by sponsors", "Participation certificate issued"],
  },
  {
    id: "694b8250e05d2e916a74a590",
    cmeId: "CME-2026-001",
    title: "Psychiatry & Mental Health in Clinical Practice",
    description: "Bridging the gap between psychiatry and general medicine — identifying, managing and referring common mental health conditions in everyday clinical settings.",
    speciality: ["Psychiatry"],
    cmeCategories: ["Seminar", "Clinical Update"],
    startDate: "2027-02-14T10:00:00Z",
    endDate: "2027-02-15T16:00:00Z",
    startTime: "10:00 AM",
    endTime: "04:00 PM",
    location: { address: "Nimhans Convention Centre", city: "Bengaluru", state: "Karnataka", country: "India", zipCode: "560029" },
    registrationFees: [
      { category: "Doctor", price: 3500, rule: "Early Bird", discountPercent: 15 },
      { category: "Student", price: 1000, rule: "Standard", discountPercent: 0 },
    ],
    credits: 10,
    totalSeats: 250,
    registeredSeats: 58,
    isActive: true,
    schedule: [
      { date: "2027-02-14T00:00:00Z", time: "10:30 AM - 12:00 PM", topics: "Depression & Anxiety — Diagnosis to Prescription" },
      { date: "2027-02-15T00:00:00Z", time: "10:00 AM - 12:00 PM", topics: "Psychotic Disorders in Primary Care Settings" },
    ],
    speakers: [
      { name: "Dr. Priya Sharma", speciality: "Psychiatry", designation: "Associate Professor, NIMHANS", isKeySpeaker: true, details: "Liaison psychiatry and cognitive neuroscience expert.", profileImage: "" },
    ],
    organizer: { organization: "Indian Psychiatric Society", email: "ips@psychiatry.in", phone: "+91-8033001122", website: "https://indianpsychiatricsociety.org", committee: "CME Committee" },
    contact: { name: "Dr. Leena Thomas", phoneNumber: "+91-8033001122", email: "leena@ips.org" },
    paymentDetails: { accountNumber: "445566778899", accountName: "Indian Psychiatric Society", ifscCode: "AXIS0000999", upiCode: "ips@axisbank", date: "2027-12-01T00:00:00Z" },
    additionalInformation: ["Role-play sessions included", "Case discussion format", "Recording available post-event"],
  },
];
