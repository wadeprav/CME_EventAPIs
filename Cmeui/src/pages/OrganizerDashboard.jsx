import {useState } from 'react';
import { NavLink, Outlet } from "react-router-dom";
import { useSelector } from "react-redux";
import {
  LayoutDashboard,
  CalendarPlus,
  ListChecks,
  CreditCard,
  ChevronLeft, 
  ChevronRight,
  UserCog,
  Menu,
  X,
} from "lucide-react";
import { ROLES } from "./constants";

export default function OrganizerDashboard() {
  const [collapsed, setCollapsed] = useState(false);
  const [mobileMenuOpen, setMobileMenuOpen] = useState(false);
  const user = useSelector((state) => state.auth.user);
  const isAdmin = user?.userRole === ROLES.ADMIN;

  return (
    <div className="min-h-[calc(100vh-50px)] bg-gray-50 md:flex">
      <div className="md:hidden sticky top-0 z-30 bg-white border-b border-gray-200 px-4 py-3 flex items-center justify-between">
        <div>
          <h2 className="text-sm font-semibold text-blue-600">
            {isAdmin ? "Admin Panel" : "Organizer Panel"}
          </h2>
          <p className="text-xs text-gray-500">
            {user?.prefix} {user?.firstName}
          </p>
        </div>

        <button
          type="button"
          onClick={() => setMobileMenuOpen((v) => !v)}
          className="p-2 rounded-lg hover:bg-gray-100"
          aria-label={mobileMenuOpen ? "Close organizer menu" : "Open organizer menu"}
          aria-expanded={mobileMenuOpen}
        >
          {mobileMenuOpen ? <X size={20} /> : <Menu size={20} />}
        </button>
      </div>

      {mobileMenuOpen && (
        <div className="md:hidden border-b border-gray-200 bg-white px-3 py-3 shadow-sm">
          <nav className="grid gap-1">
            <SidebarLink
              to="/organizer"
              label="My CMEs"
              icon={<LayoutDashboard size={18} />}
              end
              collapsed={false}
              onNavigate={() => setMobileMenuOpen(false)}
            />
            <SidebarLink
              to="/organizer/add"
              label="Add CME"
              icon={<CalendarPlus size={18} />}
              collapsed={false}
              onNavigate={() => setMobileMenuOpen(false)}
            />
            <SidebarLink
              to="/organizer/registrations"
              label="Registrations"
              icon={<ListChecks size={18} />}
              collapsed={false}
              onNavigate={() => setMobileMenuOpen(false)}
            />
            <SidebarLink
              to="/organizer/payments"
              label="Payments"
              icon={<CreditCard size={18} />}
              collapsed={false}
              onNavigate={() => setMobileMenuOpen(false)}
            />
            {isAdmin && (
              <SidebarLink
                to="/organizer/users"
                label="User Management"
                icon={<UserCog size={18} />}
                collapsed={false}
                onNavigate={() => setMobileMenuOpen(false)}
              />
            )}
          </nav>
        </div>
      )}

       {/* Sidebar */}
        <aside
          className={`bg-white border-r border-gray-200 hidden md:flex flex-col transition-all duration-300
            ${collapsed ? "w-16" : "w-50"}
          `}
        >
        <div className="p-5 border-b flex items-center justify-between">
          {!collapsed && (
            <div>
              <h2 className="text-lg font-semibold text-blue-600">
                {isAdmin ? "Admin Panel" : "Organizer Panel"}
              </h2>
              <p className="text-xs text-gray-500 mt-1">
                {user?.prefix} {user?.firstName}
              </p>
            </div>
          )}

          <button
            onClick={() => setCollapsed((v) => !v)}
            className="p-1.5 rounded hover:bg-gray-100"
            title={collapsed ? "Expand sidebar" : "Collapse sidebar"}
          >
            {collapsed ? <ChevronRight size={18} /> : <ChevronLeft size={18} />}
          </button>
        </div>

        <nav className="flex-1 p-3 space-y-1">
          <SidebarLink
            to="/organizer"
            label="My CMEs"
            icon={<LayoutDashboard size={collapsed ? 22 : 18} />}
            end
            collapsed={collapsed}
          />

          <SidebarLink
            to="/organizer/add"
            label="Add CME"
            icon={<CalendarPlus size={collapsed ? 22 : 18} />}
            collapsed={collapsed}
          />

          <SidebarLink
            to="/organizer/registrations"
            label="Registrations"
            icon={<ListChecks size={collapsed ? 22 : 18} />}
            collapsed={collapsed}
          />

          <SidebarLink
            to="/organizer/payments"
            label="Payments"
            icon={<CreditCard size={collapsed ? 22 : 18} />}
            collapsed={collapsed}
          />

          {/* Admin-only: User Management */}
          {isAdmin && (
            <>
              {!collapsed && (
                <p className="px-4 pt-4 pb-1 text-[9px] font-black uppercase tracking-widest text-slate-300">
                  Admin
                </p>
              )}
              <SidebarLink
                to="/organizer/users"
                label="User Management"
                icon={<UserCog size={collapsed ? 22 : 18} />}
                collapsed={collapsed}
              />
            </>
          )}
        </nav>
      </aside>
      {/* Main Content */}
      <main className="flex-1 flex flex-col">
        {/* Content Area */}
        <div className="flex-1 p-4 overflow-auto">
          <Outlet />
        </div>
      </main>
    </div>
  );
}

/* ---------------- Sidebar Link Component ---------------- */

function SidebarLink({ to, label, icon, end, collapsed, onNavigate }) {
  return (
    <NavLink
      to={to}
      end={end}
      onClick={onNavigate}
      title={collapsed ? label : undefined}
      className={({ isActive }) =>
        `flex items-center ${
          collapsed ? "justify-center" : "gap-3"
        } px-4 py-3 rounded-lg text-sm font-medium transition
        ${
          isActive
            ? "bg-blue-50 text-blue-600"
            : "text-gray-600 hover:bg-gray-100"
        }`
      }
    >
      <span
        className={collapsed ? "scale-125" : ""}
      >
        {icon}
      </span>

      {!collapsed && <span>{label}</span>}
    </NavLink>
  );
}
