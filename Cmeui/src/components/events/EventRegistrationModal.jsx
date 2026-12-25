import { X } from "lucide-react";
import { useSelector } from "react-redux";
import RegistrationFees from "./RegistrationFees";
import PaymentDetails from "./PaymentDetails";
import PaymentForm, { PAYMENT_FORM_ID } from "./PaymentForm";

const EventRegistrationModal = ({ event, user, onClose }) => {
  const { submitting, successMessage } = useSelector((s) => s.cmeRegistration);

  return (
    <div
      className="fixed inset-0 bg-black/50 backdrop-blur-sm flex items-center justify-center z-50 p-4"
      onClick={onClose}
    >
      {/* Modal panel: header + scroll body + sticky footer */}
      <div
        className="bg-white w-full max-w-2xl rounded-2xl shadow-2xl flex flex-col max-h-[90vh]"
        onClick={(e) => e.stopPropagation()}
      >

        {/* ── Fixed Header ───────────────────────────────────────── */}
        <div className="flex items-start justify-between px-6 py-5 border-b border-slate-100 shrink-0">
          <div>
            <h2 className="text-lg font-black text-slate-900 leading-tight pr-6">
              {event.title}
            </h2>
            <p className="text-xs text-slate-400 font-semibold mt-1 uppercase tracking-widest">
              Complete registration · Submit payment proof below
            </p>
          </div>
          <button
            onClick={onClose}
            aria-label="Close"
            className="shrink-0 w-9 h-9 flex items-center justify-center rounded-full bg-slate-100 hover:bg-red-50 hover:text-red-500 text-slate-500 transition-all"
          >
            <X size={18} strokeWidth={2.5} />
          </button>
        </div>

        {/* ── Scrollable Middle ───────────────────────────────────── */}
        <div className="overflow-y-auto flex-1 px-6 py-5 space-y-5">
          <RegistrationFees fees={event.registrationFees} />
          <PaymentDetails paymentDetails={event.paymentDetails} />
          <PaymentForm
            eventId={event.cmeId}
            email={user?.email || user?.phone}
          />
        </div>

        {/* ── Fixed Footer (always visible) ──────────────────────── */}
        <div className="shrink-0 px-6 py-4 border-t border-slate-100 bg-slate-50/60 rounded-b-2xl flex gap-3">
          <button
            type="button"
            onClick={onClose}
            className="flex-1 py-3 rounded-xl text-sm font-black uppercase tracking-wider text-slate-500 border border-slate-200 bg-white hover:bg-slate-100 transition-all"
          >
            Cancel
          </button>

          {successMessage ? (
            <button
              type="button"
              onClick={onClose}
              className="flex-[2] py-3 rounded-xl text-sm font-black uppercase tracking-wider text-white bg-emerald-600 hover:bg-emerald-700 transition-all"
            >
              Done ✓
            </button>
          ) : (
            <button
              type="submit"
              form={PAYMENT_FORM_ID}
              disabled={submitting}
              className={`flex-[2] py-3 rounded-xl text-sm font-black uppercase tracking-wider text-white transition-all ${
                submitting
                  ? "bg-blue-300 cursor-not-allowed"
                  : "bg-blue-600 hover:bg-blue-700 shadow-lg shadow-blue-100"
              }`}
            >
              {submitting ? "Submitting…" : "Submit Registration"}
            </button>
          )}
        </div>

      </div>
    </div>
  );
};

export default EventRegistrationModal;
