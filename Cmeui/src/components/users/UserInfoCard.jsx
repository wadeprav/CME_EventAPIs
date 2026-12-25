import React, { useState, useEffect } from "react";
import { useSelector } from "react-redux";
import axiosInstance from "../../services/axiosinstance";
import toast from "react-hot-toast";
import { 
  Mail, Phone, MapPin, Award, Briefcase, Edit3, X, 
  ShieldCheck, Building2, Landmark, Loader2, Save,
  GraduationCap, Globe, Users, Calendar, UserCheck, Plus, Trash2,
  Info, Link2, AlertCircle, TrendingUp, Clock
} from "lucide-react";
import { MEDICAL_SPECIALIZATIONS } from "../constants/medicalSpecializations";
import { dateFormatter } from "../utils/dataFormatter";
import { MOCK_TOKEN } from "../../redux/auth/mockUsers";

/* --- 1. REFINED UI SUB-COMPONENTS --- */
const CardSection = ({ title, icon: Icon, children }) => (
  <div className="bg-white border border-slate-200 rounded-2xl mb-6 shadow-sm overflow-hidden">
    <div className="px-6 py-4 border-b border-slate-50 flex items-center gap-3 bg-slate-50/30">
      <Icon size={18} className="text-slate-500" />
      <h3 className="text-sm font-bold text-slate-800 tracking-tight uppercase">{title}</h3>
    </div>
    <div className="p-6">{children}</div>
  </div>
);

const ROLE_STYLES = {
  ADMIN:     "bg-rose-50 border-rose-200 text-rose-600",
  ORGANIZER: "bg-violet-50 border-violet-200 text-violet-600",
  DOCTOR:    "bg-blue-50 border-blue-200 text-blue-600",
  STUDENT:   "bg-teal-50 border-teal-200 text-teal-600",
};
const ROLE_LABELS = {
  ADMIN:     "Admin",
  ORGANIZER: "Organizer",
  DOCTOR:    "Doctor",
  STUDENT:   "Student",
};

const InfoItem = ({ label, value, icon: Icon }) => (
  <div className="flex items-start gap-3 py-2">
    {Icon && <Icon size={14} className="mt-1 text-slate-400" />}
    <div>
      <p className="text-[10px] font-bold text-slate-400 uppercase leading-none mb-1">{label}</p>
      <p className="text-sm font-semibold text-slate-700">{value || "—"}</p>
    </div>
  </div>
);

const TagList = ({ items = [], emptyLabel = "Not added yet.", colorClass = "bg-indigo-50 border-indigo-100 text-indigo-600" }) => (
  Array.isArray(items) && items.filter(Boolean).length > 0 ? (
    <div className="flex flex-wrap gap-2">
      {items.filter(Boolean).map((item, i) => (
        <span key={i} className={`px-3 py-1 rounded-full text-[10px] font-black uppercase border ${colorClass}`}>{item}</span>
      ))}
    </div>
  ) : (
    <p className="text-sm text-slate-400 italic">{emptyLabel}</p>
  )
);

export default function UserInfoCard({ selectedUser }) {
  const [user, setUser] = useState(null);
  const [loading, setLoading] = useState(true);
  const [isEditing, setIsEditing] = useState(false);
  const [editData, setEditData] = useState({});
  const [isLocalFallback, setIsLocalFallback] = useState(false);

  // Detect mock session so we skip the real API call entirely
  const token = useSelector((state) => state.auth.token);
  const isMockSession = token === MOCK_TOKEN;

  useEffect(() => { fetchUserProfile(); }, [selectedUser?.email]);

  const fetchUserProfile = async () => {
    if (!selectedUser?.email) return;

    // ── Mock session: use the rich selectedUser data directly, no API call ──
    if (isMockSession) {
      setUser(selectedUser);
      setEditData(selectedUser);
      setIsLocalFallback(false);
      setLoading(false);
      return;
    }

    try {
      setLoading(true);
      const response = await axiosInstance.get("/api/User/GetUser", { params: { email: selectedUser.email } });
      setUser(response.data);
      setEditData(response.data);
      setIsLocalFallback(false);
    } catch {
      toast.error("Sync failed, showing cached profile");
      setUser((prev) => prev ?? selectedUser);
      setEditData((prev) => (Object.keys(prev || {}).length ? prev : selectedUser));
      setIsLocalFallback(true);
    } finally {
      setLoading(false);
    }
  };

  const handleUpdate = async (e) => {
    e.preventDefault();
    // In a mock session, just apply the edits locally — no real API call
    if (isMockSession) {
      setUser(editData);
      setIsEditing(false);
      toast.success("Mock profile updated locally 🎭");
      return;
    }
    try {
      setLoading(true);
      await axiosInstance.put(`/api/User/${editData.id}`, editData);
      toast.success("Professional records synchronized");
      setIsEditing(false);
      fetchUserProfile();
    } catch { toast.error("Update failed"); } finally { setLoading(false); }
  };

  if (loading && !user) return <div className="flex h-96 items-center justify-center"><Loader2 className="animate-spin text-indigo-500" size={32}/></div>;

  if (!user) {
    return (
      <div className="flex flex-col h-96 items-center justify-center gap-3 text-slate-400">
        <ShieldCheck size={32} className="opacity-40" />
        <p className="text-sm font-bold uppercase tracking-widest">Profile data unavailable</p>
        <button
          onClick={fetchUserProfile}
          className="mt-2 px-5 py-2 text-xs font-bold uppercase tracking-widest bg-slate-900 text-white rounded-xl hover:bg-slate-800 transition-all"
        >
          Retry
        </button>
      </div>
    );
  }

  return (
    <div className="max-w-7xl mx-auto bg-[#fafafa] min-h-screen font-sans antialiased pb-20">
      
      {/* 1. TOP NAV / HEADER */}
      <div className="bg-white border-b border-slate-200 sticky top-0 z-40 px-6 py-4">
        <div className="max-w-6xl mx-auto flex flex-col md:flex-row justify-between items-center gap-4">
          <div className="flex items-center gap-5">
            <div className="h-16 w-16 rounded-2xl bg-slate-900 flex items-center justify-center text-white shadow-lg text-xl font-black">
              {user.firstName ? user.firstName.charAt(0).toUpperCase() : <UserCheck size={28} />}
            </div>
            <div>
              <h1 className="text-xl font-black text-slate-900">
                {user.prefix} {user.firstName} {user.lastName}
              </h1>
              <div className="flex items-center gap-2 mt-0.5 flex-wrap">
                <p className="text-xs font-bold text-indigo-600 uppercase tracking-widest">{user.specialization || "Specialization not set"}</p>
                {user.userRole && (
                  <span className={`inline-flex items-center text-[9px] font-black uppercase px-2 py-0.5 rounded-full border ${ROLE_STYLES[user.userRole] || "bg-slate-50 border-slate-200 text-slate-600"}`}>
                    {ROLE_LABELS[user.userRole] || user.userRole}
                  </span>
                )}
                {user.verified !== undefined && (
                  <span className={`inline-flex items-center gap-1 text-[9px] font-black uppercase px-2 py-0.5 rounded-full border ${
                    user.verified ? "bg-emerald-50 text-emerald-600 border-emerald-100" : "bg-amber-50 text-amber-600 border-amber-100"
                  }`}>
                    {user.verified ? <ShieldCheck size={10} /> : <AlertCircle size={10} />}
                    {user.verified ? "Verified" : "Pending"}
                  </span>
                )}
              </div>
            </div>
          </div>
          <button onClick={() => setIsEditing(true)} className="flex items-center gap-2 px-6 py-3 bg-white border border-slate-200 rounded-xl text-xs font-bold uppercase tracking-widest hover:bg-slate-50 transition-all shadow-sm">
            <Edit3 size={14} /> Edit Credentials
          </button>
        </div>

        {isMockSession && (
          <div className="max-w-6xl mx-auto mt-3 flex items-center gap-2 text-[10px] font-bold text-violet-600 bg-violet-50 border border-violet-100 rounded-xl px-4 py-2">
            <Info size={13} className="shrink-0" />
            Mock session — all profile data is local. Edits update in-memory only and reset on logout.
          </div>
        )}

        {!isMockSession && isLocalFallback && (
          <div className="max-w-6xl mx-auto mt-3 flex items-center gap-2 text-[10px] font-bold text-amber-600 bg-amber-50 border border-amber-100 rounded-xl px-4 py-2">
            <AlertCircle size={14} className="shrink-0" />
            Showing local session data — extended profile could not be loaded from server. Fields like bio, certifications, and memberships require a server sync.
            <button onClick={fetchUserProfile} className="ml-auto underline underline-offset-2 hover:text-amber-700">Retry sync</button>
          </div>
        )}
      </div>

      <div className="max-w-6xl mx-auto px-6 mt-8 grid grid-cols-1 lg:grid-cols-12 gap-8">
        
        {/* 2. LEFT CONTENT (The meat of the profile) */}
        <div className="lg:col-span-8">
          
          {/* STATS OVERVIEW */}
          <div className="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-6 gap-4 mb-6">
            <StatBox label="CME Points" value={user.totalCreditPoints} />
            <StatBox label="Experience" value={user.experience} suffix=" yrs" />
            <StatBox label="Registrations" value={user.registeredEvents} />
            <StatBox label="Events Made" value={user.createdEvents} />
            <StatBox label="Certifications" value={(user.certifications || []).length} />
            <StatBox label="Memberships" value={(user.professionalMemberships || []).length} />
          </div>

          {/* PROFILE COMPLETENESS */}
          <ProfileCompleteness user={user} />

          <CardSection title="Professional Bio" icon={Info}>
            <p className="text-sm text-slate-600 leading-relaxed">
              {user.bio || <span className="italic text-slate-400">No professional bio added yet. Click "Edit Credentials" to add one.</span>}
            </p>
          </CardSection>

          <CardSection title="Career Timeline" icon={Briefcase}>
            {(user.professionalExperiences?.length > 0) ? (
              <ol className="relative border-l-2 border-indigo-100 ml-3 space-y-0">
                {user.professionalExperiences.map((exp, i) => (
                  <li key={i} className="mb-8 ml-6 last:mb-0">
                    {/* dot */}
                    <span className="absolute -left-[9px] flex h-4 w-4 items-center justify-center rounded-full bg-indigo-600 ring-4 ring-white shadow">
                      <Briefcase size={8} className="text-white" />
                    </span>
                    {/* card */}
                    <div className="bg-white border border-slate-100 rounded-2xl p-5 shadow-sm hover:shadow-md transition-shadow">
                      <div className="flex flex-col sm:flex-row sm:items-start sm:justify-between gap-1 mb-2">
                        <div>
                          <h4 className="text-sm font-black text-slate-900">{exp.designation}</h4>
                          <p className="text-xs font-bold text-indigo-600 uppercase tracking-wide mt-0.5">{exp.employer}</p>
                        </div>
                        <span className="inline-flex items-center gap-1 shrink-0 text-[10px] font-bold text-slate-400 bg-slate-50 border border-slate-100 rounded-full px-3 py-1 whitespace-nowrap">
                          <Clock size={10} />
                          {exp.startDate ? new Date(exp.startDate).getFullYear() : "?"} — {exp.endDate ? new Date(exp.endDate).getFullYear() : "Present"}
                        </span>
                      </div>
                      {exp.description && (
                        <p className="text-sm text-slate-500 leading-relaxed mt-2 border-t border-slate-50 pt-2">{exp.description}</p>
                      )}
                    </div>
                  </li>
                ))}
              </ol>
            ) : (
              <div className="flex flex-col items-center py-8 gap-3 text-slate-300">
                <Briefcase size={36} strokeWidth={1} />
                <p className="text-sm text-slate-400 italic">No career history added yet.</p>
                <button
                  onClick={() => setIsEditing(true)}
                  className="text-xs font-black uppercase tracking-widest text-indigo-500 hover:text-indigo-700 transition-colors"
                >
                  + Add career entry
                </button>
              </div>
            )}
          </CardSection>

          <CardSection title="Board Certifications & Credentials" icon={Award}>
            <TagList items={user.certifications} emptyLabel="No board certifications added yet." />
          </CardSection>

          <CardSection title="Education & Academic" icon={GraduationCap}>
            <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
              <InfoItem label="Primary Medical Education" value={user.education} />
              <InfoItem label="Higher Education" value={user.higherEducation} />
            </div>
          </CardSection>

          <CardSection title="Professional Memberships & Associations" icon={Users}>
            <TagList
              items={user.professionalMemberships}
              emptyLabel="No professional memberships added yet."
              colorClass="bg-slate-50 border-slate-200 text-slate-600"
            />
          </CardSection>

          {user.organization && (
            <CardSection title="Executive Leadership" icon={Users}>
              <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                {user.executiveMembers?.map((m, i) => (
                  <div key={i} className="p-4 rounded-xl border border-slate-100 bg-slate-50/30">
                    <p className="text-sm font-bold text-slate-800">{m.fullName}</p>
                    <p className="text-[10px] font-bold text-indigo-500 uppercase">{m.designation}</p>
                    <p className="text-[10px] text-slate-400 mt-1 italic">{m.contactNumber}</p>
                  </div>
                ))}
              </div>
            </CardSection>
          )}
        </div>

        {/* 3. RIGHT SIDEBAR (Identity & Location) */}
        <div className="lg:col-span-4 space-y-6">
          <div className="bg-white border border-slate-200 rounded-2xl p-6 shadow-sm">
            <h4 className="text-[10px] font-black uppercase text-slate-400 tracking-widest mb-6">Identity Records</h4>
            <div className="space-y-4">
              {user.userRole && (
                <div className="flex items-center gap-3 py-2">
                  <UserCheck size={14} className="mt-0 text-slate-400 shrink-0" />
                  <div>
                    <p className="text-[10px] font-bold text-slate-400 uppercase leading-none mb-1">Account Role</p>
                    <span className={`inline-flex items-center text-[10px] font-black uppercase px-3 py-0.5 rounded-full border ${ROLE_STYLES[user.userRole] || "bg-slate-50 border-slate-200 text-slate-600"}`}>
                      {ROLE_LABELS[user.userRole] || user.userRole}
                    </span>
                  </div>
                </div>
              )}
              <InfoItem label="Official Email" value={user.email} icon={Mail} />
              {user.username && user.username !== user.email && (
                <InfoItem label="Username" value={user.username} icon={Info} />
              )}
              <InfoItem label="Primary Phone" value={user.mobile} icon={Phone} />
              <InfoItem label="Secondary Phone" value={user.secondaryPhone} icon={Phone} />
              <InfoItem label="License Number" value={user.licenseNumber} icon={Landmark} />
              <InfoItem
                label="License Expiry"
                value={user.licenseExpiry ? dateFormatter(user.licenseExpiry) : ""}
                icon={Calendar}
              />
              <InfoItem label="Affiliated Hospital" value={user.hospitalOrClinic} icon={Building2} />
            </div>
            {user.verified !== undefined && (
              <div className={`flex items-center gap-2 mt-4 px-3 py-2 rounded-xl text-[10px] font-black uppercase tracking-widest border ${
                user.verified ? "bg-emerald-50 text-emerald-600 border-emerald-100" : "bg-amber-50 text-amber-600 border-amber-100"
              }`}>
                {user.verified ? <ShieldCheck size={14} /> : <AlertCircle size={14} />}
                {user.verified ? "Verified Professional" : "Verification Pending"}
              </div>
            )}
          </div>

          <div className="bg-white border border-slate-200 rounded-2xl p-6 shadow-sm">
            <h4 className="text-[10px] font-black uppercase text-slate-400 tracking-widest mb-6">Location Details</h4>
            <div className="space-y-4">
              <InfoItem label="Address" value={user.address} icon={MapPin} />
              <InfoItem label="City / State" value={`${user.city}, ${user.state}`} />
              <InfoItem label="Country" value={user.country} icon={Globe} />
            </div>
          </div>

          <div className="bg-white border border-slate-200 rounded-2xl p-6 shadow-sm">
            <h4 className="text-[10px] font-black uppercase text-slate-400 tracking-widest mb-4">Languages Spoken</h4>
            <TagList items={user.languages} emptyLabel="Not specified." colorClass="bg-blue-50 border-blue-100 text-blue-600" />
          </div>

          <div className="bg-white border border-slate-200 rounded-2xl p-6 shadow-sm">
            <h4 className="text-[10px] font-black uppercase text-slate-400 tracking-widest mb-4">Professional Links</h4>
            {[
              { label: "Website", value: user.website },
              { label: "LinkedIn", value: user.linkedIn },
              { label: "ResearchGate", value: user.researchGate },
            ].filter((l) => l.value) .length > 0 ? (
              <div className="space-y-3">
                {[
                  { label: "Website", value: user.website },
                  { label: "LinkedIn", value: user.linkedIn },
                  { label: "ResearchGate", value: user.researchGate },
                ].filter((l) => l.value).map((l) => (
                  <a
                    key={l.label}
                    href={/^https?:\/\//.test(l.value) ? l.value : `https://${l.value}`}
                    target="_blank"
                    rel="noreferrer"
                    className="flex items-center gap-2 text-sm font-semibold text-indigo-600 hover:underline"
                  >
                    <Link2 size={14} /> {l.label}
                  </a>
                ))}
              </div>
            ) : (
              <p className="text-sm text-slate-400 italic">No links added.</p>
            )}
          </div>

          {user.organizationName && (
            <div className="bg-slate-900 rounded-2xl p-6 text-white shadow-xl shadow-slate-200">
               <p className="text-[10px] font-bold text-slate-400 uppercase tracking-widest mb-2">Organization</p>
               <h4 className="text-lg font-bold">{user.organizationName}</h4>
               <div className="mt-4 inline-flex items-center gap-2 px-3 py-1 bg-white/10 rounded-full text-[10px] font-bold uppercase tracking-tighter">
                  <ShieldCheck size={12} className="text-emerald-400" /> Professional Entity
               </div>
            </div>
          )}
        </div>
      </div>

      {/* 4. EDIT DRAWER MODAL */}
      {isEditing && (
        <div className="fixed inset-0 z-[100] flex justify-end">
          <div className="absolute inset-0 bg-slate-900/40 backdrop-blur-sm" onClick={() => setIsEditing(false)} />
          <div className="relative w-full max-w-3xl bg-white h-full shadow-2xl flex flex-col animate-in slide-in-from-right duration-300">
            <div className="px-8 py-6 border-b border-slate-100 flex justify-between items-center bg-white sticky top-0 z-10">
              <div>
                <h2 className="text-sm font-black uppercase tracking-widest text-slate-800">Edit Professional Records</h2>
                <p className="text-[10px] text-slate-400 font-bold uppercase mt-1">Updates will reflect across all events</p>
              </div>
              <button onClick={() => setIsEditing(false)} className="p-2 hover:bg-slate-100 rounded-full text-slate-400 transition-colors"><X size={24}/></button>
            </div>
            
            <form onSubmit={handleUpdate} className="flex-1 overflow-y-auto p-8 space-y-10">
              
              {/* BASIC INFO */}
              <div className="space-y-6">
                <h3 className="text-xs font-black uppercase text-indigo-600 border-b border-indigo-50 pb-2">Basic Identity</h3>
                <div className="grid grid-cols-3 gap-4">
                  <EditInput label="Prefix" value={editData.prefix} onChange={(v) => setEditData({...editData, prefix: v})} />
                  <EditInput label="First Name" value={editData.firstName} onChange={(v) => setEditData({...editData, firstName: v})} />
                  <EditInput label="Last Name" value={editData.lastName} onChange={(v) => setEditData({...editData, lastName: v})} />
                </div>
                <div className="grid grid-cols-3 gap-4">
                  <EditSelect
                    label="Specialization"
                    value={editData.specialization}
                    onChange={(v) => setEditData({...editData, specialization: v})}
                    options={MEDICAL_SPECIALIZATIONS}
                  />
                  <EditInput label="License Number" value={editData.licenseNumber} onChange={(v) => setEditData({...editData, licenseNumber: v})} />
                  <EditInput label="License Expiry" type="date" value={editData.licenseExpiry} onChange={(v) => setEditData({...editData, licenseExpiry: v})} />
                </div>
                <EditInput
                  label="Professional Bio"
                  textarea
                  value={editData.bio}
                  onChange={(v) => setEditData({...editData, bio: v})}
                />
              </div>

              {/* CREDENTIALS & MEMBERSHIPS */}
              <div className="space-y-6">
                <h3 className="text-xs font-black uppercase text-indigo-600 border-b border-indigo-50 pb-2">Credentials & Memberships</h3>
                <TagInputEdit
                  label="Board Certifications (comma-separated)"
                  value={editData.certifications}
                  onChange={(v) => setEditData({...editData, certifications: v})}
                  placeholder="Board Certified Cardiologist, Fellow of ACC..."
                />
                <TagInputEdit
                  label="Professional Memberships (comma-separated)"
                  value={editData.professionalMemberships}
                  onChange={(v) => setEditData({...editData, professionalMemberships: v})}
                  placeholder="Indian Medical Association, American Heart Association..."
                />
              </div>

              {/* LANGUAGES & PROFESSIONAL LINKS */}
              <div className="space-y-6">
                <h3 className="text-xs font-black uppercase text-indigo-600 border-b border-indigo-50 pb-2">Languages & Professional Links</h3>
                <TagInputEdit
                  label="Languages Spoken (comma-separated)"
                  value={editData.languages}
                  onChange={(v) => setEditData({...editData, languages: v})}
                  placeholder="English, Hindi, Marathi..."
                />
                <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
                  <EditInput label="Website" value={editData.website} onChange={(v) => setEditData({...editData, website: v})} />
                  <EditInput label="LinkedIn" value={editData.linkedIn} onChange={(v) => setEditData({...editData, linkedIn: v})} />
                  <EditInput label="ResearchGate" value={editData.researchGate} onChange={(v) => setEditData({...editData, researchGate: v})} />
                </div>
              </div>

              {/* EXPERIENCE LIST EDITOR */}
              <div className="space-y-6">
                <div className="flex justify-between items-center border-b border-indigo-50 pb-2">
                  <h3 className="text-xs font-black uppercase text-indigo-600">Career History</h3>
                  <button type="button" onClick={() => {
                    const newExp = { employer: "", designation: "", startDate: "", endDate: "", description: "" };
                    setEditData({...editData, professionalExperiences: [...(editData.professionalExperiences || []), newExp]});
                  }} className="flex items-center gap-1 text-[10px] font-bold bg-indigo-50 text-indigo-600 px-3 py-1.5 rounded-lg hover:bg-indigo-100 transition-all">
                    <Plus size={14}/> Add Position
                  </button>
                </div>
                <div className="space-y-4">
                  {editData.professionalExperiences?.map((exp, idx) => (
                    <div key={idx} className="p-5 border border-slate-200 rounded-2xl bg-slate-50/50 relative group">
                      <button type="button" onClick={() => {
                        const filtered = editData.professionalExperiences.filter((_, i) => i !== idx);
                        setEditData({...editData, professionalExperiences: filtered});
                      }} className="absolute top-4 right-4 text-slate-300 hover:text-red-500"><Trash2 size={16}/></button>
                      <div className="grid grid-cols-2 gap-4 mb-4">
                        <EditInput label="Employer" value={exp.employer} onChange={(v) => {
                          const updated = [...editData.professionalExperiences]; updated[idx].employer = v; setEditData({...editData, professionalExperiences: updated});
                        }} />
                        <EditInput label="Designation" value={exp.designation} onChange={(v) => {
                          const updated = [...editData.professionalExperiences]; updated[idx].designation = v; setEditData({...editData, professionalExperiences: updated});
                        }} />
                      </div>
                      <div className="grid grid-cols-2 gap-4 mb-4">
                        <EditInput label="Start Date" type="date" value={exp.startDate} onChange={(v) => {
                          const updated = [...editData.professionalExperiences]; updated[idx].startDate = v; setEditData({...editData, professionalExperiences: updated});
                        }} />
                        <EditInput label="End Date" type="date" value={exp.endDate} onChange={(v) => {
                          const updated = [...editData.professionalExperiences]; updated[idx].endDate = v; setEditData({...editData, professionalExperiences: updated});
                        }} />
                      </div>
                      <EditInput label="Description" textarea value={exp.description} onChange={(v) => {
                        const updated = [...editData.professionalExperiences]; updated[idx].description = v; setEditData({...editData, professionalExperiences: updated});
                      }} />
                    </div>
                  ))}
                </div>
              </div>

              {/* EDUCATION & ORG */}
              <div className="space-y-6">
                <h3 className="text-xs font-black uppercase text-indigo-600 border-b border-indigo-50 pb-2">Academic & Location</h3>
                <div className="grid grid-cols-2 gap-4">
                  <EditInput label="Primary Education" value={editData.education} onChange={(v) => setEditData({...editData, education: v})} />
                  <EditInput label="Higher Education" value={editData.higherEducation} onChange={(v) => setEditData({...editData, higherEducation: v})} />
                </div>
                <div className="grid grid-cols-3 gap-4">
                  <EditInput label="City" value={editData.city} onChange={(v) => setEditData({...editData, city: v})} />
                  <EditInput label="State" value={editData.state} onChange={(v) => setEditData({...editData, state: v})} />
                  <EditInput label="Country" value={editData.country} onChange={(v) => setEditData({...editData, country: v})} />
                </div>
              </div>
            </form>

            <div className="p-8 border-t border-slate-100 flex gap-4 bg-white sticky bottom-0">
              <button onClick={() => setIsEditing(false)} className="flex-1 py-4 text-xs font-bold text-slate-500 uppercase border border-slate-200 rounded-2xl hover:bg-slate-50 transition-all">Discard Changes</button>
              <button onClick={handleUpdate} className="flex-[2] py-4 bg-slate-900 text-white rounded-2xl text-xs font-bold uppercase tracking-[0.2em] shadow-xl hover:bg-slate-800 transition-all flex items-center justify-center gap-2">
                {loading ? <Loader2 className="animate-spin" size={16}/> : <Save size={16}/>}
                Commit Synchronization
              </button>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}

/* --- HELPERS --- */
const StatBox = ({ label, value, suffix = "" }) => (
  <div className="bg-white p-5 rounded-2xl border border-slate-200 shadow-sm text-center">
    <p className="text-[10px] font-bold text-slate-400 uppercase mb-1">{label}</p>
    <p className="text-xl font-black text-slate-800 tracking-tight">
      {value === undefined || value === null || value === "" ? "—" : `${value}${suffix}`}
    </p>
  </div>
);

const COMPLETENESS_FIELDS = [
  { key: "bio",                     label: "Bio",             check: (u) => !!u.bio },
  { key: "specialization",          label: "Specialization",  check: (u) => !!u.specialization },
  { key: "licenseNumber",           label: "License",         check: (u) => !!u.licenseNumber },
  { key: "mobile",                  label: "Phone",           check: (u) => !!u.mobile },
  { key: "education",               label: "Education",       check: (u) => !!u.education },
  { key: "experience",              label: "Experience",      check: (u) => u.experience > 0 },
  { key: "professionalExperiences", label: "Career",          check: (u) => (u.professionalExperiences?.length || 0) > 0 },
  { key: "certifications",          label: "Certifications",  check: (u) => (u.certifications?.length || 0) > 0 },
  { key: "languages",               label: "Languages",       check: (u) => (u.languages?.length || 0) > 0 },
  { key: "city",                    label: "Location",        check: (u) => !!u.city },
];

const ProfileCompleteness = ({ user }) => {
  const filled = COMPLETENESS_FIELDS.filter(f => f.check(user));
  const pct = Math.round((filled.length / COMPLETENESS_FIELDS.length) * 100);
  const missing = COMPLETENESS_FIELDS.filter(f => !f.check(user));
  const color = pct >= 80 ? "bg-emerald-500" : pct >= 50 ? "bg-amber-400" : "bg-rose-400";
  const label = pct >= 80 ? "Excellent" : pct >= 50 ? "Good" : "Incomplete";

  return (
    <div className="bg-white border border-slate-200 rounded-2xl p-5 shadow-sm mb-6">
      <div className="flex items-center justify-between mb-3">
        <div className="flex items-center gap-2">
          <TrendingUp size={16} className="text-slate-400" />
          <span className="text-xs font-black uppercase tracking-widest text-slate-600">Profile Completeness</span>
        </div>
        <span className={`text-xs font-black uppercase tracking-widest px-3 py-0.5 rounded-full ${
          pct >= 80 ? "bg-emerald-50 text-emerald-600" : pct >= 50 ? "bg-amber-50 text-amber-600" : "bg-rose-50 text-rose-500"
        }`}>{label} · {pct}%</span>
      </div>
      <div className="w-full bg-slate-100 rounded-full h-2 mb-3">
        <div className={`h-2 rounded-full transition-all duration-700 ${color}`} style={{ width: `${pct}%` }} />
      </div>
      {missing.length > 0 && (
        <p className="text-[10px] text-slate-400 font-semibold">
          Missing: {missing.map(f => f.label).join(" · ")}
        </p>
      )}
    </div>
  );
};

const EditInput = ({ label, value, onChange, type = "text", textarea = false }) => (
  <div className="space-y-1">
    <label className="text-[10px] font-black text-slate-400 uppercase tracking-widest ml-1">{label}</label>
    {textarea ? (
      <textarea value={value || ""} onChange={(e) => onChange(e.target.value)} className="w-full bg-slate-50 border border-slate-200 rounded-xl px-4 py-3 text-sm focus:bg-white focus:border-indigo-500 outline-none transition-all min-h-[80px]" />
    ) : (
      <input type={type} value={value || ""} onChange={(e) => onChange(e.target.value)} className="w-full bg-slate-50 border border-slate-200 rounded-xl px-4 py-3 text-sm focus:bg-white focus:border-indigo-500 outline-none transition-all" />
    )}
  </div>
);

const EditSelect = ({ label, value, onChange, options = [] }) => {
  // Preserve any existing/custom value even if it isn't part of the known list,
  // so we never silently wipe out data already saved on the profile.
  const hasCustomValue = value && !options.includes(value);

  return (
    <div className="space-y-1">
      <label className="text-[10px] font-black text-slate-400 uppercase tracking-widest ml-1">{label}</label>
      <select
        value={value || ""}
        onChange={(e) => onChange(e.target.value)}
        className="w-full bg-slate-50 border border-slate-200 rounded-xl px-4 py-3 text-sm focus:bg-white focus:border-indigo-500 outline-none transition-all"
      >
        <option value="">Select specialization...</option>
        {hasCustomValue && <option value={value}>{value}</option>}
        {options.map((opt) => (
          <option key={opt} value={opt}>{opt}</option>
        ))}
      </select>
    </div>
  );
};

const TagInputEdit = ({ label, value = [], onChange, placeholder }) => (
  <div className="space-y-1">
    <label className="text-[10px] font-black text-slate-400 uppercase tracking-widest ml-1">{label}</label>
    <input
      type="text"
      placeholder={placeholder || "Comma-separated values..."}
      value={(value || []).join(", ")}
      onChange={(e) => onChange(e.target.value.split(",").map((s) => s.trim()))}
      className="w-full bg-slate-50 border border-slate-200 rounded-xl px-4 py-3 text-sm focus:bg-white focus:border-indigo-500 outline-none transition-all"
      autoComplete="off"
    />
    {(value || []).filter(Boolean).length > 0 && (
      <div className="flex flex-wrap gap-2 pt-1">
        {value.map((v, i) => v && (
          <span key={i} className="px-2 py-0.5 bg-indigo-50 border border-indigo-100 text-indigo-600 text-[10px] font-black rounded-full uppercase">{v}</span>
        ))}
      </div>
    )}
  </div>
);
