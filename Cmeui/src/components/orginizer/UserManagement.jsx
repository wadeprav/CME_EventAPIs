import React, { useEffect, useState, useMemo, useRef } from "react";
import { useSelector } from "react-redux";
import { AgGridReact } from "ag-grid-react";
import { ModuleRegistry, AllCommunityModule } from "ag-grid-community";
import {
  UserCheck, UserX, Search, Users, Clock, ShieldCheck, RefreshCw,
} from "lucide-react";
import axiosInstance from "../../services/axiosinstance";
import toast from "react-hot-toast";
import { MOCK_TOKEN, MOCK_INACTIVE_USERS } from "../../redux/auth/mockUsers";

import "ag-grid-community/styles/ag-theme-alpine.css";

ModuleRegistry.registerModules([AllCommunityModule]);

const ROLE_COLORS = {
  DOCTOR:    "bg-blue-50 text-blue-600 border-blue-100",
  ORGANIZER: "bg-violet-50 text-violet-600 border-violet-100",
  STUDENT:   "bg-teal-50 text-teal-600 border-teal-100",
  ADMIN:     "bg-rose-50 text-rose-600 border-rose-100",
};

export default function UserManagement() {
  const token = useSelector((s) => s.auth.token);
  const isMockSession = token === MOCK_TOKEN;

  const gridRef = useRef();
  const [rowData, setRowData] = useState([]);
  const [loading, setLoading] = useState(false);
  const [searchText, setSearchText] = useState("");
  const [roleFilter, setRoleFilter] = useState("ALL");

  /* ── Fetch ───────────────────────────────────────────────────────── */
  const fetchInactiveUsers = async () => {
    setLoading(true);
    try {
      if (isMockSession) {
        await new Promise((r) => setTimeout(r, 300)); // simulate latency
        setRowData(MOCK_INACTIVE_USERS.map((u) => ({ ...u }))); // copy so mutations don't bleed
      } else {
        const res = await axiosInstance.get("/api/User/GetAllUsers");
        const allUsers = res.data || [];
        // Filter to only inactive/pending users
        setRowData(allUsers.filter((u) => u.isActive === false));
      }
    } catch {
      toast.error("Failed to load pending users");
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => { fetchInactiveUsers(); }, [isMockSession]);

  /* ── Activate ────────────────────────────────────────────────────── */
  const handleActivate = async (row) => {
    const original = { ...row };
    // Optimistic remove from pending list
    setRowData((prev) => prev.filter((u) => u.id !== row.id));
    try {
      if (!isMockSession) {
        // PUT /api/User/{id} — full user object with isActive: true
        const payload = {
          ...row,
          isActive: true,
          // ensure required fields expected by API are present
          password: row.password ?? "",
          resetPasswordToken: row.resetPasswordToken ?? "",
          organization: row.organization ?? false,
          registeredEvents: row.registeredEvents ?? 0,
          totalCreditPoints: row.totalCreditPoints ?? 0,
          createdEvents: row.createdEvents ?? 0,
          experience: row.experience ?? 0,
          createdAt: row.createdAt ?? new Date().toISOString(),
          createdBy: row.createdBy ?? "",
          updatedAt: new Date().toISOString(),
          updatedBy: row.email,
        };
        await axiosInstance.put(`/api/User/${row.id}`, payload);
      }
      toast.success(`${row.prefix} ${row.firstName} ${row.lastName} activated ✓`);
    } catch {
      setRowData((prev) => [original, ...prev]);
      toast.error("Activation failed — rolled back");
    }
  };

  /* ── Reject ──────────────────────────────────────────────────────── */
  const handleReject = async (row) => {
    const original = { ...row };
    setRowData((prev) => prev.filter((u) => u.id !== row.id));
    try {
      if (!isMockSession) {
        await axiosInstance.delete(`/api/User/${row.id}`);
      }
      toast.success(`${row.prefix} ${row.firstName} ${row.lastName} rejected & removed`);
    } catch {
      setRowData((prev) => [original, ...prev]);
      toast.error("Rejection failed — rolled back");
    }
  };

  /* ── Filtered data ───────────────────────────────────────────────── */
  const filteredData = useMemo(() => {
    if (roleFilter === "ALL") return rowData;
    return rowData.filter((u) => u.userRole === roleFilter);
  }, [rowData, roleFilter]);

  /* ── Counts ──────────────────────────────────────────────────────── */
  const counts = useMemo(() => ({
    total:     rowData.length,
    doctors:   rowData.filter((u) => u.userRole === "DOCTOR").length,
    organizers:rowData.filter((u) => u.userRole === "ORGANIZER").length,
    students:  rowData.filter((u) => u.userRole === "STUDENT").length,
  }), [rowData]);

  /* ── Columns ─────────────────────────────────────────────────────── */
  const columnDefs = useMemo(() => [
    {
      headerName: "User",
      field: "firstName",
      flex: 2,
      minWidth: 220,
      cellRenderer: ({ data: u }) => (
        <div className="flex flex-col justify-center h-full py-1">
          <span className="text-sm font-bold text-slate-800">
            {u.prefix} {u.firstName} {u.lastName}
          </span>
          <span className="text-[10px] text-slate-400 font-semibold">{u.email}</span>
        </div>
      ),
    },
    {
      headerName: "Phone",
      field: "mobile",
      width: 140,
      cellClass: "text-xs font-semibold text-slate-600",
    },
    {
      headerName: "Role",
      field: "userRole",
      width: 130,
      cellRenderer: ({ value }) => (
        <div className="flex items-center h-full">
          <span className={`px-2 py-0.5 rounded-full border text-[10px] font-black uppercase tracking-wider ${ROLE_COLORS[value] || "bg-slate-50 text-slate-500 border-slate-200"}`}>
            {value}
          </span>
        </div>
      ),
    },
    {
      headerName: "Specialization",
      field: "specialization",
      flex: 1,
      minWidth: 150,
      cellClass: "text-xs font-semibold text-slate-600",
    },
    {
      headerName: "Organization",
      field: "organizationName",
      flex: 1,
      minWidth: 150,
      cellRenderer: ({ value }) => (
        <span className="text-xs text-slate-500">{value || "—"}</span>
      ),
    },
    {
      headerName: "Registered",
      field: "registeredAt",
      width: 140,
      cellRenderer: ({ value }) => (
        <span className="text-xs font-semibold text-slate-500">
          {value ? new Date(value).toLocaleDateString("en-IN", { day: "2-digit", month: "short", year: "numeric" }) : "—"}
        </span>
      ),
    },
    {
      headerName: "Actions",
      field: "id",
      width: 180,
      sortable: false,
      filter: false,
      cellRenderer: ({ data: row }) => (
        <div className="flex items-center gap-2 h-full">
          <button
            onClick={() => handleActivate(row)}
            title="Activate"
            className="flex items-center gap-1 px-3 py-1.5 bg-emerald-50 hover:bg-emerald-100 text-emerald-700 border border-emerald-200 rounded-lg text-[10px] font-black uppercase tracking-wider transition-all"
          >
            <UserCheck size={12} /> Activate
          </button>
          <button
            onClick={() => handleReject(row)}
            title="Reject"
            className="flex items-center gap-1 px-3 py-1.5 bg-rose-50 hover:bg-rose-100 text-rose-600 border border-rose-200 rounded-lg text-[10px] font-black uppercase tracking-wider transition-all"
          >
            <UserX size={12} /> Reject
          </button>
        </div>
      ),
    },
  ], [rowData]);

  return (
    <div className="bg-[#fafafa] min-h-screen">
      <div className="max-w-7xl mx-auto p-6 space-y-6">

        {/* ── Header ─────────────────────────────────────── */}
        <div className="flex flex-col md:flex-row justify-between items-start md:items-center gap-4">
          <div>
            <div className="flex items-center gap-2 mb-1">
              <Users className="text-slate-400" size={20} />
              <h2 className="text-xl font-black text-slate-900 tracking-tight uppercase">User Management</h2>
              {isMockSession && (
                <span className="inline-flex items-center gap-1 text-[9px] font-black uppercase px-2 py-0.5 rounded-full border bg-violet-50 border-violet-200 text-violet-600">
                  🎭 Mock
                </span>
              )}
            </div>
            <p className="text-xs font-bold text-slate-400 uppercase tracking-widest">
              Review & activate newly registered accounts
            </p>
          </div>
          <button
            onClick={fetchInactiveUsers}
            className="flex items-center gap-2 px-4 py-2 bg-white border border-slate-200 rounded-xl text-xs font-bold uppercase tracking-widest text-slate-500 hover:bg-slate-50 transition-all shadow-sm"
          >
            <RefreshCw size={13} /> Refresh
          </button>
        </div>

        {/* ── Stat Cards ─────────────────────────────────── */}
        <div className="grid grid-cols-2 md:grid-cols-4 gap-4">
          <StatCard label="Pending Total" value={counts.total} icon={Clock} color="text-amber-500" bg="bg-amber-50" />
          <StatCard label="Doctors"       value={counts.doctors}    icon={ShieldCheck} color="text-blue-600"   bg="bg-blue-50" />
          <StatCard label="Organizers"    value={counts.organizers} icon={Users}       color="text-violet-600" bg="bg-violet-50" />
          <StatCard label="Students"      value={counts.students}   icon={UserCheck}   color="text-teal-600"   bg="bg-teal-50" />
        </div>

        {/* ── Filters + Search ───────────────────────────── */}
        <div className="flex flex-col sm:flex-row items-start sm:items-center gap-3">
          <div className="flex gap-2 flex-wrap">
            {["ALL", "DOCTOR", "ORGANIZER", "STUDENT"].map((r) => (
              <button
                key={r}
                onClick={() => setRoleFilter(r)}
                className={`px-4 py-2 rounded-xl text-[10px] font-black uppercase tracking-widest border transition-all ${
                  roleFilter === r
                    ? "bg-slate-900 text-white border-slate-900"
                    : "bg-white text-slate-500 border-slate-200 hover:bg-slate-50"
                }`}
              >
                {r === "ALL" ? `All (${counts.total})` : r}
              </button>
            ))}
          </div>
          <div className="relative ml-auto">
            <Search className="absolute left-3 top-1/2 -translate-y-1/2 text-slate-400" size={14} />
            <input
              type="text"
              placeholder="Search users…"
              value={searchText}
              onChange={(e) => {
                setSearchText(e.target.value);
                gridRef.current?.api?.setGridOption("quickFilterText", e.target.value);
              }}
              className="pl-9 pr-4 py-2 bg-white border border-slate-200 rounded-xl text-xs font-medium focus:ring-4 focus:ring-indigo-50 outline-none w-64 transition-all"
            />
          </div>
        </div>

        {/* ── Grid ───────────────────────────────────────── */}
        <div className="bg-white border border-slate-200 rounded-2xl shadow-sm overflow-hidden">
          <div className="p-4 border-b border-slate-50 flex items-center gap-2">
            <Clock size={15} className="text-amber-500" />
            <span className="text-[10px] font-black text-slate-500 uppercase tracking-widest">
              {filteredData.length} Pending Activation{filteredData.length !== 1 ? "s" : ""}
            </span>
          </div>

          {loading ? (
            <div className="flex items-center justify-center h-48 gap-3 text-slate-400">
              <RefreshCw size={20} className="animate-spin" />
              <span className="text-sm font-semibold">Loading pending users…</span>
            </div>
          ) : filteredData.length === 0 ? (
            <div className="flex flex-col items-center justify-center h-48 gap-3 text-slate-300">
              <UserCheck size={40} strokeWidth={1} />
              <p className="text-sm font-bold text-slate-400">All clear — no pending activations</p>
            </div>
          ) : (
            <div className="ag-theme-alpine custom-grid" style={{ height: 500, width: "100%" }}>
              <AgGridReact
                ref={gridRef}
                rowData={filteredData}
                columnDefs={columnDefs}
                defaultColDef={{
                  sortable: true,
                  filter: true,
                  resizable: true,
                  headerClass: "text-[10px] font-black uppercase tracking-widest text-slate-400 bg-slate-50/50",
                }}
                rowHeight={64}
                headerHeight={48}
                animateRows
              />
            </div>
          )}
        </div>
      </div>

      <style>{`
        .custom-grid .ag-root-wrapper { border: none !important; border-radius: 0 !important; }
        .custom-grid .ag-header { border-bottom: 1px solid #f1f5f9 !important; }
        .custom-grid .ag-row { border-bottom: 1px solid #f8fafc !important; }
        .custom-grid .ag-cell { display: flex; align-items: center; border: none !important; }
        .custom-grid .ag-header-cell-label { justify-content: start !important; }
        .ag-theme-alpine {
          --ag-font-family: 'Inter', sans-serif;
          --ag-font-size: 13px;
          --ag-header-background-color: #fbfcfd;
          --ag-odd-row-background-color: #ffffff;
          --ag-row-hover-color: #f8fafc;
          --ag-selected-row-background-color: #eff6ff;
        }
      `}</style>
    </div>
  );
}

const StatCard = ({ label, value, icon: Icon, color, bg }) => (
  <div className={`${bg} rounded-2xl p-5 border border-white shadow-sm flex items-center gap-4`}>
    <div className="p-2 bg-white rounded-xl shadow-sm">
      <Icon className={color} size={20} />
    </div>
    <div>
      <p className="text-[10px] font-black text-slate-400 uppercase tracking-widest mb-0.5">{label}</p>
      <p className="text-2xl font-black text-slate-800 leading-none">{value}</p>
    </div>
  </div>
);

