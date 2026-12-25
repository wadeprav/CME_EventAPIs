/**
 * Mock users for local development / testing.
 * Covers all four roles with rich profile data matching the UserInfoCard fields.
 * Used by the "Dev Login" panel in AuthModal when the backend is unavailable.
 *
 * paymentRegistrations matches the shape expected by PaymentHistory.jsx:
 *   [{ cmeId, paymentDetails: [{ amount, status, transactionId, modeOfPayment, date }] }]
 *
 * cmeIds reference the fallback events in eventsApi.js:
 *   "CME-2025-001" → Advanced Cardiology Update 2025   (12 credits, ₹5,000)
 *   "CME-2025-014" → Digital Healthcare & AI Symposium  (8 credits, ₹4,000)
 */

const MOCK_TOKEN = "mock.jwt.token.for.local.dev.only";

export const MOCK_USERS = [
  {
    // ── identity ──────────────────────────────────────────────
    id: "mock-001",
    username: "dr.priya@cme.dev",
    email: "dr.priya@cme.dev",
    prefix: "Dr",
    firstName: "Priya",
    lastName: "Sharma",
    mobile: "9876543210",
    secondaryPhone: "",
    userRole: "DOCTOR",

    // ── professional ──────────────────────────────────────────
    specialization: "Cardiology",
    experience: 12,
    bio: "Senior interventional cardiologist with 12+ years of experience in complex coronary interventions and structural heart disease. Published researcher and CME faculty member.",
    licenseNumber: "MCI-2014-KA-54321",
    licenseExpiry: "2026-12-31",
    hospitalOrClinic: "Manipal Hospital, Bengaluru",

    // ── credentials ───────────────────────────────────────────
    certifications: [
      "Fellow of the American College of Cardiology (FACC)",
      "Board Certified in Interventional Cardiology",
      "Advanced Cardiac Life Support (ACLS)",
    ],
    professionalMemberships: [
      "Indian Medical Association",
      "Cardiological Society of India",
      "American Heart Association",
    ],
    education: "MBBS – AIIMS New Delhi",
    higherEducation: "MD Cardiology – PGIMER Chandigarh",

    // ── location ──────────────────────────────────────────────
    address: "12, MG Road",
    city: "Bengaluru",
    state: "Karnataka",
    country: "India",

    // ── links & languages ─────────────────────────────────────
    languages: ["English", "Hindi", "Kannada"],
    website: "https://drpriyasharma.in",
    linkedIn: "linkedin.com/in/drpriyasharma",
    researchGate: "researchgate.net/profile/Priya_Sharma_Cardio",

    // ── stats ─────────────────────────────────────────────
    totalCreditPoints: 48,
    registeredEvents: 6,
    createdEvents: 0,
    verified: true,

    // ── career timeline ───────────────────────────────────
    professionalExperiences: [
      {
        employer: "Manipal Hospital, Bengaluru",
        designation: "Senior Consultant – Interventional Cardiology",
        startDate: "2018-06-01",
        endDate: "",
        description: "Leading the structural heart disease programme. Performing > 200 complex PCIs and TAVI procedures annually. Faculty for national and international CME programmes.",
      },
      {
        employer: "Narayana Health, Bengaluru",
        designation: "Associate Consultant – Cardiology",
        startDate: "2015-08-01",
        endDate: "2018-05-31",
        description: "Managed a high-volume OPD and inpatient cardiology unit. Trained junior residents in echocardiography and stress testing.",
      },
      {
        employer: "PGIMER, Chandigarh",
        designation: "Senior Resident – DM Cardiology",
        startDate: "2012-07-01",
        endDate: "2015-07-31",
        description: "Completed DM Cardiology residency. Published two peer-reviewed papers in the Indian Heart Journal on coronary microvascular disease.",
      },
    ],

    // ── payment history (PaymentHistory.jsx raw rowData shape) ─
    paymentRegistrations: [
      {
        cmeId: "CME-2025-001",
        paymentDetails: [
          {
            amount: 4500,
            status: "Confirmed",
            transactionId: "TXN-PRIYA-001",
            modeOfPayment: "UPI",
            date: "2025-02-28T10:30:00Z",
          },
        ],
      },
      {
        cmeId: "CME-2025-014",
        paymentDetails: [
          {
            amount: 3400,
            status: "Confirmed",
            transactionId: "TXN-PRIYA-002",
            modeOfPayment: "Bank Transfer",
            date: "2025-05-10T09:00:00Z",
          },
        ],
      },
    ],
  },

  {
    id: "mock-002",
    username: "organizer@cme.dev",
    email: "organizer@cme.dev",
    prefix: "Dr",
    firstName: "Ramesh",
    lastName: "Kulkarni",
    mobile: "9123456780",
    secondaryPhone: "8012345678",
    userRole: "ORGANIZER",

    specialization: "General Medicine",
    experience: 18,
    bio: "Academic physician and medical education director. Organized 30+ national CME programs across India. Passionate about continuous professional development for frontline doctors.",
    licenseNumber: "MCI-2006-MH-11234",
    licenseExpiry: "2027-06-30",
    hospitalOrClinic: "KEM Hospital, Mumbai",
    organizationName: "MedEd India Pvt. Ltd.",

    certifications: [
      "Certified Medical Educator (CME)",
      "DNB General Medicine",
    ],
    professionalMemberships: [
      "Indian Medical Association",
      "Association of Physicians of India",
      "Medical Council of India",
    ],
    education: "MBBS – Grant Medical College, Mumbai",
    higherEducation: "MD General Medicine – KEM Hospital Mumbai",

    address: "45, Linking Road",
    city: "Mumbai",
    state: "Maharashtra",
    country: "India",

    languages: ["English", "Hindi", "Marathi"],
    website: "https://mededindia.org",
    linkedIn: "linkedin.com/in/drrameshkulkarni",
    researchGate: "",

    totalCreditPoints: 120,
    registeredEvents: 15,
    createdEvents: 12,
    verified: true,

    professionalExperiences: [
      {
        employer: "MedEd India Pvt. Ltd.",
        designation: "Director – Medical Education",
        startDate: "2016-01-01",
        endDate: "",
        description: "Founded and scaled a national CME platform organizing 30+ conferences annually across 12 cities. Oversees curriculum design, faculty coordination, and accreditation processes.",
      },
      {
        employer: "KEM Hospital, Mumbai",
        designation: "Consultant Physician & Associate Professor",
        startDate: "2010-09-01",
        endDate: "2015-12-31",
        description: "Managed 40-bed general medicine ward. Taught undergraduate and postgraduate medical students. Member of the hospital ethics committee.",
      },
      {
        employer: "Bombay Hospital & Medical Research Centre",
        designation: "Junior Resident – General Medicine",
        startDate: "2006-08-01",
        endDate: "2010-08-31",
        description: "Completed residency training in general internal medicine. Developed expertise in managing polytrauma, sepsis, and metabolic disorders.",
      },
    ],

    paymentRegistrations: [
      {
        cmeId: "CME-2025-001",
        paymentDetails: [
          {
            amount: 5000,
            status: "Confirmed",
            transactionId: "TXN-RAM-001",
            modeOfPayment: "Bank Transfer",
            date: "2025-01-20T11:00:00Z",
          },
        ],
      },
      {
        cmeId: "CME-2025-014",
        paymentDetails: [
          {
            amount: 4000,
            status: "Pending",
            transactionId: "TXN-RAM-002",
            modeOfPayment: "UPI",
            date: "2025-06-01T14:00:00Z",
          },
        ],
      },
    ],
  },

  {
    id: "mock-003",
    username: "admin@cme.dev",
    email: "admin@cme.dev",
    prefix: "Mr",
    firstName: "Arjun",
    lastName: "Patel",
    mobile: "9988776655",
    secondaryPhone: "",
    userRole: "ADMIN",

    specialization: "Healthcare Administration",
    experience: 8,
    bio: "Platform administrator overseeing CME event quality, user management, and compliance. Background in health informatics and medical education policy.",
    licenseNumber: "",
    licenseExpiry: "",
    hospitalOrClinic: "CME Platform HQ",

    certifications: ["Certified Health Informatician", "PMP® Certified"],
    professionalMemberships: ["HIMSS India", "Healthcare IT Association of India"],
    education: "B.Tech Computer Science – IIT Bombay",
    higherEducation: "MBA Healthcare – IIM Ahmedabad",

    address: "10, Tech Park, Whitefield",
    city: "Bengaluru",
    state: "Karnataka",
    country: "India",

    languages: ["English", "Gujarati", "Hindi"],
    website: "",
    linkedIn: "linkedin.com/in/arjunpatel-admin",
    researchGate: "",

    totalCreditPoints: 0,
    registeredEvents: 0,
    createdEvents: 0,
    verified: true,

    professionalExperiences: [
      {
        employer: "CME Platform HQ",
        designation: "Platform Administrator",
        startDate: "2022-04-01",
        endDate: "",
        description: "Responsible for user management, event quality assurance, compliance reporting, and platform operations. Liaison between organizers and regulatory bodies.",
      },
      {
        employer: "Apollo HealthTech",
        designation: "Health Informatics Analyst",
        startDate: "2019-06-01",
        endDate: "2022-03-31",
        description: "Implemented HMIS integrations and digital health records systems. Managed data pipelines for clinical reporting.",
      },
    ],

    // Admin has no personal CME registrations
    paymentRegistrations: [],
  },

  {
    id: "mock-004",
    username: "student@cme.dev",
    email: "student@cme.dev",
    prefix: "Dr",
    firstName: "Meera",
    lastName: "Nair",
    mobile: "9000123456",
    secondaryPhone: "",
    userRole: "STUDENT",

    specialization: "Pediatrics",
    experience: 1,
    bio: "Final-year MD Pediatrics resident at JIPMER. Actively attending CME programs to build expertise in neonatal care and pediatric infectious diseases.",
    licenseNumber: "TEMP-2024-TN-00892",
    licenseExpiry: "2025-12-31",
    hospitalOrClinic: "JIPMER, Puducherry",

    certifications: ["Pediatric Advanced Life Support (PALS)", "Neonatal Resuscitation Program (NRP)"],
    professionalMemberships: ["Indian Academy of Pediatrics"],
    education: "MBBS – JIPMER Puducherry",
    higherEducation: "MD Pediatrics (in progress) – JIPMER",

    address: "Hostel Block C, JIPMER Campus",
    city: "Puducherry",
    state: "Puducherry",
    country: "India",

    languages: ["English", "Tamil", "Malayalam"],
    website: "",
    linkedIn: "",
    researchGate: "",

    totalCreditPoints: 8,
    registeredEvents: 2,
    createdEvents: 0,
    verified: false,

    professionalExperiences: [
      {
        employer: "JIPMER, Puducherry",
        designation: "Junior Resident – MD Pediatrics",
        startDate: "2024-08-01",
        endDate: "",
        description: "Currently completing MD Pediatrics residency. Rotations in neonatology, pediatric emergency, and pediatric infectious diseases. Actively attending CME workshops to build subspecialty knowledge.",
      },
    ],

    paymentRegistrations: [
      {
        // Free registration — no payment details
        cmeId: "CME-2025-014",
        paymentDetails: [],
      },
    ],
  },
];

/**
 * Returns the mock payment registrations for a given email.
 * Returns [] if no mock user matches.
 */
export const getMockPaymentRegistrations = (email) => {
  const mockUser = MOCK_USERS.find((u) => u.email === email);
  return mockUser?.paymentRegistrations ?? [];
};

// ─────────────────────────────────────────────────────────────────────────────
// ORGANIZER MOCK DATA
// ─────────────────────────────────────────────────────────────────────────────

export const MOCK_ORGANIZER_CMES = [
  {
    cmeId: "CME-2025-052",
    title: "General Medicine Bootcamp — Free CME",
    speciality: ["General Medicine"],
    cmeCategories: ["Seminar"],
    startDate: "2027-01-10T09:00:00Z",
    endDate: "2027-01-10T17:00:00Z",
    credits: 8,
    totalSeats: 600,
    registeredSeats: 210,
    isActive: true,
  },
  {
    cmeId: "CME-2025-061",
    title: "Internal Medicine Review Course 2025",
    speciality: ["Internal Medicine", "General Medicine"],
    cmeCategories: ["Clinical Update", "Conference"],
    startDate: "2027-10-25T09:00:00Z",
    endDate: "2027-10-26T17:00:00Z",
    credits: 12,
    totalSeats: 350,
    registeredSeats: 180,
    isActive: true,
  },
  {
    cmeId: "CME-2025-070",
    title: "Rational Prescribing in Primary Care",
    speciality: ["General Medicine", "Family Medicine"],
    cmeCategories: ["Seminar"],
    startDate: "2027-11-30T10:00:00Z",
    endDate: "2027-11-30T17:00:00Z",
    credits: 6,
    totalSeats: 200,
    registeredSeats: 44,
    isActive: true,
  },
];

export const MOCK_REGISTRATIONS_BY_CME = {
  "CME-2025-052": [
    { id: "1", emailId: "dr.priya@cme.dev", isCMEAttended: true, cmeId: "CME-2025-052" },
    { id: "2", emailId: "student@cme.dev", isCMEAttended: false, cmeId: "CME-2025-052" },
    { id: "3", emailId: "john.doe@hospital.in", isCMEAttended: true, cmeId: "CME-2025-052" },
    { id: "4", emailId: "dr.rashida@clinic.com", isCMEAttended: false, cmeId: "CME-2025-052" },
    { id: "5", emailId: "intern.vijay@medcollege.edu", isCMEAttended: true, cmeId: "CME-2025-052" },
  ],
  "CME-2025-061": [
    { id: "6", emailId: "dr.priya@cme.dev", isCMEAttended: true, cmeId: "CME-2025-061" },
    { id: "7", emailId: "nikhil.sharma@aiims.edu", isCMEAttended: false, cmeId: "CME-2025-061" },
    { id: "8", emailId: "dr.kavitha.r@apollo.com", isCMEAttended: true, cmeId: "CME-2025-061" },
    { id: "9", emailId: "deepak.menon@kempgh.in", isCMEAttended: false, cmeId: "CME-2025-061" },
  ],
  "CME-2025-070": [
    { id: "10", emailId: "gp.patel@clinic.in", isCMEAttended: false, cmeId: "CME-2025-070" },
    { id: "11", emailId: "dr.saranya@primary.health.in", isCMEAttended: false, cmeId: "CME-2025-070" },
  ],
};

export const MOCK_PAYMENTS_BY_CME = {
  "CME-2025-052": [
    { id: "1", emailId: "dr.priya@cme.dev", cmeId: "CME-2025-052", paymentDetails: [] },
    { id: "2", emailId: "student@cme.dev", cmeId: "CME-2025-052", paymentDetails: [] },
    { id: "3", emailId: "john.doe@hospital.in", cmeId: "CME-2025-052", paymentDetails: [] },
    { id: "4", emailId: "dr.rashida@clinic.com", cmeId: "CME-2025-052", paymentDetails: [] },
    { id: "5", emailId: "intern.vijay@medcollege.edu", cmeId: "CME-2025-052", paymentDetails: [] },
  ],
  "CME-2025-061": [
    { id: "6", emailId: "dr.priya@cme.dev", cmeId: "CME-2025-061", paymentDetails: [{ amount: 3150, status: "Confirmed", transactionId: "TXN-061-001", modeOfPayment: "UPI" }] },
    { id: "7", emailId: "nikhil.sharma@aiims.edu", cmeId: "CME-2025-061", paymentDetails: [{ amount: 3500, status: "Pending", transactionId: "TXN-061-002", modeOfPayment: "Bank Transfer" }] },
    { id: "8", emailId: "dr.kavitha.r@apollo.com", cmeId: "CME-2025-061", paymentDetails: [{ amount: 3150, status: "Confirmed", transactionId: "TXN-061-003", modeOfPayment: "UPI" }] },
    { id: "9", emailId: "deepak.menon@kempgh.in", cmeId: "CME-2025-061", paymentDetails: [{ amount: 3500, status: "Rejected", transactionId: "TXN-061-004", modeOfPayment: "Cash" }] },
  ],
  "CME-2025-070": [
    { id: "10", emailId: "gp.patel@clinic.in", cmeId: "CME-2025-070", paymentDetails: [{ amount: 2500, status: "Pending", transactionId: "TXN-070-001", modeOfPayment: "UPI" }] },
    { id: "11", emailId: "dr.saranya@primary.health.in", cmeId: "CME-2025-070", paymentDetails: [{ amount: 2500, status: "Pending", transactionId: "TXN-070-002", modeOfPayment: "Bank Transfer" }] },
  ],
};

export { MOCK_TOKEN };

// ─────────────────────────────────────────────────────────────────────────────
// MOCK INACTIVE USERS — shown in the Admin > User Management screen
// ─────────────────────────────────────────────────────────────────────────────
export const MOCK_INACTIVE_USERS = [
  { id: "pending-001", prefix: "Dr", firstName: "Anjali", lastName: "Verma",    email: "anjali.verma@gmail.com",       mobile: "9812345670", userRole: "DOCTOR",    specialization: "Dermatology",       organizationName: "",                  registeredAt: "2026-07-20T10:15:00Z", isActive: false },
  { id: "pending-002", prefix: "Dr", firstName: "Suresh",  lastName: "Nair",    email: "suresh.nair@hospital.in",      mobile: "9923456781", userRole: "DOCTOR",    specialization: "Orthopedics",       organizationName: "",                  registeredAt: "2026-07-21T08:45:00Z", isActive: false },
  { id: "pending-003", prefix: "Dr", firstName: "Kavitha", lastName: "Menon",   email: "kavitha.menon@clinic.com",     mobile: "8834567892", userRole: "ORGANIZER", specialization: "General Medicine",  organizationName: "Kerala Med Events", registeredAt: "2026-07-22T14:30:00Z", isActive: false },
  { id: "pending-004", prefix: "Mr", firstName: "Rohan",   lastName: "Desai",   email: "rohan.desai@medcollege.edu",   mobile: "7745678903", userRole: "STUDENT",   specialization: "Cardiology",        organizationName: "",                  registeredAt: "2026-07-23T09:00:00Z", isActive: false },
  { id: "pending-005", prefix: "Dr", firstName: "Preethi", lastName: "Iyer",    email: "preethi.iyer@aiims.in",        mobile: "9956789014", userRole: "DOCTOR",    specialization: "Neurology",         organizationName: "",                  registeredAt: "2026-07-24T11:20:00Z", isActive: false },
  { id: "pending-006", prefix: "Dr", firstName: "Karan",   lastName: "Malhotra",email: "karan.malhotra@pgimer.edu.in", mobile: "9067890125", userRole: "ORGANIZER", specialization: "Gastroenterology",  organizationName: "North India CME",   registeredAt: "2026-07-25T16:10:00Z", isActive: false },
  { id: "pending-007", prefix: "Ms", firstName: "Divya",   lastName: "Pillai",  email: "divya.pillai@medschool.in",    mobile: "8178901236", userRole: "STUDENT",   specialization: "Pediatrics",        organizationName: "",                  registeredAt: "2026-07-26T07:55:00Z", isActive: false },
  { id: "pending-008", prefix: "Dr", firstName: "Arun",    lastName: "Kumar",   email: "arun.kumar@apollo.com",        mobile: "9289012347", userRole: "DOCTOR",    specialization: "Pulmonology",       organizationName: "",                  registeredAt: "2026-07-26T13:40:00Z", isActive: false },
];

