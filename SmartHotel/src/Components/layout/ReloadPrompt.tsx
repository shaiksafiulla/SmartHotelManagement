
import { useRegisterSW } from "virtual:pwa-register/react";
import { RefreshCw, X } from "lucide-react";

function ReloadPrompt() {
  const {
    needRefresh: [needRefresh, setNeedRefresh],
    offlineReady: [offlineReady, setOfflineReady],
    updateServiceWorker,
  } = useRegisterSW();

  function close() {
    setNeedRefresh(false);
    setOfflineReady(false);
  }

  if (!needRefresh && !offlineReady) {
    return null;
  }

  return (
    <div className="fixed bottom-5 right-5 z-50 w-[calc(100%-2.5rem)] max-w-sm rounded-lg border bg-white p-4 shadow-lg">

      <div className="flex items-start gap-3">

        <div className="flex-1">
          <h3 className="font-semibold text-gray-900">
            {needRefresh
              ? "New version available"
              : "SmartHotel is ready offline"}
          </h3>

          <p className="mt-1 text-sm text-gray-600">
            {needRefresh
              ? "A new version of SmartHotel is available. Refresh to update."
              : "SmartHotel has been cached and is ready for offline access."}
          </p>
        </div>

        <button
          onClick={close}
          className="text-gray-400 hover:text-gray-700"
          aria-label="Dismiss notification"
        >
          <X size={18} />
        </button>

      </div>

      {needRefresh && (
        <button
          onClick={() => updateServiceWorker(true)}
          className="mt-4 flex items-center gap-2 rounded-md bg-blue-600 px-4 py-2 text-sm font-medium text-white hover:bg-blue-700"
        >
          <RefreshCw size={16} />
          Refresh now
        </button>
      )}

    </div>
  );
}

export default ReloadPrompt;
