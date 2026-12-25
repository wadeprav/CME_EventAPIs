export default function CmeLogo({ size = "md" }) {
  const sizes = {
    sm: "h-12 px-0",
    md: "h-14 px-0",
    lg: "h-16 px-0",
  };

  return (
    <div className={`inline-flex items-center justify-center ${sizes[size]}`}>
      <img
        src="/faviconlogo.png"
        alt="CME logo"
        className="h-full w-auto min-w-[88px] object-contain"
      />
    </div>
  );
}
