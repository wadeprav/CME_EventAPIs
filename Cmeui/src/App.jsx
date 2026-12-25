import React,  {useState, useEffect} from "react";
import { Routes, Route } from "react-router-dom";
import { useNavigate } from "react-router-dom";
import { useDispatch, useSelector } from "react-redux";
import { Toaster } from "react-hot-toast";
import Home from "./pages/Home";
import Doctors from './pages/Doctors';
import OrganizerDashboard from "./pages/OrganizerDashboard";
import ProtectedRoute from "./pages/ProtectedRoute";
import Navbar from "./components/NavBar";
import AuthModal from "./components/AuthModal";
import { logout } from "./redux/auth/authSlice";
import { ROLES } from "./pages/constants";
import AddCME from "./components/orginizer/AddCme";
import MyCme from "./components/orginizer/MyCme";
import UserProfile from "./components/users/UserProfile";
import { getUpcomingEvents, getEventStats } from "./redux/events/eventsSlice";
import Registrations from "./components/orginizer/Registrations";
import Payments from "./components/orginizer/Payments";
import UserManagement from "./components/orginizer/UserManagement";


export default function App() {
  const [isAuthModalOpen, setIsAuthModalOpen] = useState(false);
  const { token } = useSelector((state) => state.auth);
  const isAuthenticated = !!token;
  const navigate = useNavigate();
  const dispatch = useDispatch();

  const handleLogin = () => {
    console.log("isAuthenticsted: ", isAuthenticated)
    // Check if user is logged in
    if (!isAuthenticated) {
      setIsAuthModalOpen(true);
      return;
   };
  };

  const handleLogout = () => {
    dispatch(logout());
    navigate("/");
  }
  useEffect(() => {
    const now = new Date().toISOString();
    dispatch(getUpcomingEvents(now));
  }, [dispatch]);

  return (
    <div>
      <Navbar onLoginClick={handleLogin} onLogoutclick={handleLogout}/>
      <AuthModal
              isOpen={isAuthModalOpen}
              onClose={() => setIsAuthModalOpen(false)}
      />
      <Routes>
        <Route path="/" element={<Home />} />
        <Route path="/doctors" element={<Doctors />} />
        <Route path="/profile" element={<UserProfile />} />
        {/* ORGANIZER LAYOUT ROUTE */}
        <Route
          path="/organizer"
          element={
            <ProtectedRoute allowedRoles={[ROLES.ADMIN, ROLES.ORGANIZER]}>
              <OrganizerDashboard />
            </ProtectedRoute>
          }
        >
          <Route index element={<MyCme />} />
          <Route path="add" element={<AddCME />} />
          <Route path="registrations" element={<Registrations/>} />
          <Route path="payments" element={<Payments />} />
          <Route path="users" element={<UserManagement />} />
        </Route>
      </Routes>
      <Toaster
        position="bottom-center"
        gutter={12}
        containerStyle={{ bottom: 24 }}
        toastOptions={{
          duration: 4000,
          // ── Base style ───────────────────────────────────────────────
          style: {
            display: "flex",
            alignItems: "center",
            gap: "10px",
            minWidth: "320px",
            maxWidth: "480px",
            padding: "14px 18px",
            borderRadius: "16px",
            fontSize: "13px",
            fontWeight: "600",
            fontFamily: "'Inter', sans-serif",
            boxShadow: "0 8px 32px rgba(0,0,0,0.12), 0 2px 8px rgba(0,0,0,0.08)",
            border: "1px solid rgba(0,0,0,0.06)",
            background: "#ffffff",
            color: "#1e293b",
            letterSpacing: "-0.01em",
          },
          // ── Per-type overrides ────────────────────────────────────────
          success: {
            duration: 3500,
            iconTheme: { primary: "#10b981", secondary: "#fff" },
            style: {
              background: "#f0fdf4",
              color: "#14532d",
              border: "1px solid #bbf7d0",
            },
          },
          error: {
            duration: 5000,
            iconTheme: { primary: "#ef4444", secondary: "#fff" },
            style: {
              background: "#fff1f2",
              color: "#7f1d1d",
              border: "1px solid #fecdd3",
            },
          },
          loading: {
            iconTheme: { primary: "#6366f1", secondary: "#fff" },
            style: {
              background: "#eef2ff",
              color: "#1e1b4b",
              border: "1px solid #c7d2fe",
            },
          },
        }}
      />
    </div>
  );
}
