import {useState} from 'react';
import { useDispatch, useSelector } from "react-redux";
import { submitCMERegistration } from "../../redux/events/cmeRegistrationSlice";
import { MOCK_TOKEN } from "../../redux/auth/mockUsers";

// ID used by the modal footer button (type="submit" form="payment-form")
export const PAYMENT_FORM_ID = "payment-form";

const PaymentForm = ({ eventId, email }) => {
  const dispatch = useDispatch();
  const token = useSelector((s) => s.auth.token);
  const isMockSession = token === MOCK_TOKEN;
  const { successMessage, errorMessage } = useSelector(
    (state) => state.cmeRegistration
  );

  const [form, setForm] = useState({
    amount: "", date: "", transactionId: "", paymentMode: "", message: "",
  });

  const handleChange = (e) => setForm({ ...form, [e.target.name]: e.target.value });

  const handleSubmit = (e) => {
    e?.preventDefault();
    if (isMockSession) {
      dispatch({ type: "cmeRegistration/submit/fulfilled", payload: { message: "Mock registration successful 🎭" } });
      return;
    }
    dispatch(submitCMERegistration({
      cmeId: eventId,
      emailId: email,
      paymentDetails: [{
        amount: Number(form.amount),
        date: new Date(form.paymentDate).toISOString(),
        status: "Pending",
        ModeOfPayment: form.paymentMode,
        modeOfPayment: form.paymentMode,
        transactionId: form.transactionId,
        message: form.message,
      }],
    }));
  };

  return (
    <form id={PAYMENT_FORM_ID} onSubmit={handleSubmit}>
      <h3 className="text-sm font-black text-slate-700 uppercase tracking-widest mb-4">Your Payment Details</h3>

      {successMessage && (
        <div className="mb-4 flex items-center gap-2 text-emerald-700 bg-emerald-50 border border-emerald-200 p-3 rounded-xl text-sm font-semibold">
          ✓ {successMessage}
        </div>
      )}
      {errorMessage && (
        <div className="mb-4 text-red-700 bg-red-50 border border-red-200 p-3 rounded-xl text-sm font-semibold">
          {errorMessage}
        </div>
      )}

      {!successMessage && (
        <div className="grid grid-cols-2 gap-3">
          <div className="flex flex-col gap-1">
            <label className="text-[10px] font-black text-slate-400 uppercase tracking-widest">Amount Paid (₹)</label>
            <input name="amount" type="number" placeholder="e.g. 5000" onChange={handleChange}
              className="w-full bg-slate-50 border border-slate-200 rounded-xl px-4 py-3 text-sm focus:bg-white focus:border-blue-500 outline-none transition-all" />
          </div>

          <div className="flex flex-col gap-1">
            <label className="text-[10px] font-black text-slate-400 uppercase tracking-widest">Payment Date</label>
            <input type="date" name="paymentDate" onChange={handleChange}
              className="w-full bg-slate-50 border border-slate-200 rounded-xl px-4 py-3 text-sm focus:bg-white focus:border-blue-500 outline-none transition-all" />
          </div>

          <div className="col-span-2 flex flex-col gap-1">
            <label className="text-[10px] font-black text-slate-400 uppercase tracking-widest">Transaction / Reference ID</label>
            <input name="transactionId" placeholder="UPI ref / UTR / Cheque no." onChange={handleChange}
              className="w-full bg-slate-50 border border-slate-200 rounded-xl px-4 py-3 text-sm focus:bg-white focus:border-blue-500 outline-none transition-all" />
          </div>

          <div className="col-span-2 flex flex-col gap-1">
            <label className="text-[10px] font-black text-slate-400 uppercase tracking-widest">Mode of Payment</label>
            <select name="paymentMode" onChange={handleChange}
              className="w-full bg-slate-50 border border-slate-200 rounded-xl px-4 py-3 text-sm focus:bg-white focus:border-blue-500 outline-none transition-all">
              <option value="">Select payment mode…</option>
              <option value="UPI">UPI</option>
              <option value="Bank Transfer">Bank Transfer (NEFT / IMPS / RTGS)</option>
              <option value="Cash">Cash</option>
              <option value="Cheque">Cheque / DD</option>
            </select>
          </div>

          <div className="col-span-2 flex flex-col gap-1">
            <label className="text-[10px] font-black text-slate-400 uppercase tracking-widest">Message (optional)</label>
            <textarea name="message" placeholder="Any additional info for the organizer…" rows={2} onChange={handleChange}
              className="w-full bg-slate-50 border border-slate-200 rounded-xl px-4 py-3 text-sm focus:bg-white focus:border-blue-500 outline-none transition-all resize-none" />
          </div>
        </div>
      )}
    </form>
  );
};

export default PaymentForm;
