import { useState } from "react";
import { ImageIcon } from "lucide-react";
import sample from "../../assets/sample.jpg";

export default function EventImage({ src, category }) {
  const [error, setError] = useState(false);
  const [loaded, setLoaded] = useState(false);

  if (!src || error) {
    return (
      <div className="relative h-44 w-full overflow-hidden">
        <img
          src={sample}
          alt=""
          aria-hidden="true"
          className="absolute inset-0 h-full w-full object-cover scale-110 blur-md brightness-95"
        />
        <div className="absolute inset-0 bg-white/20 backdrop-blur-[1px]" />
        <div className="relative z-10 flex h-full w-full items-center justify-center bg-black/5">
          <ImageIcon className="w-12 h-12 text-blue-400" />
        </div>
      </div>
    );
  }

  return (
    <div className="relative h-44 w-full overflow-hidden bg-slate-50">
      <img
        src={sample}
        alt=""
        aria-hidden="true"
        className={`absolute inset-0 h-full w-full object-cover scale-110 blur-md transition-opacity duration-300 ${
          loaded ? "opacity-0" : "opacity-100"
        }`}
      />
      <img
        src={src}
        alt=""
        loading="lazy"
        onLoad={() => setLoaded(true)}
        onError={() => setError(true)}
        className={`relative z-10 h-full w-full object-contain p-2 transition-opacity duration-300 ${
          loaded ? "opacity-100" : "opacity-0"
        }`}
      />
      {!loaded && !error && (
        <div className="absolute inset-0 flex items-center justify-center">
          <div className="h-10 w-10 rounded-full border-2 border-blue-200 border-t-blue-500 animate-spin" />
        </div>
      )}
    </div>
  );
}
