
import { WifiOff } from "lucide-react";
import { Button } from "@/components/ui/button";

function Offline() {
  function retryConnection() {
    window.location.reload();
  }

  return (
    <div className="flex min-h-screen flex-col items-center justify-center bg-gray-50 px-6 text-center">

      <div className="mb-5 rounded-full bg-amber-100 p-5">
        <WifiOff size={40} className="text-amber-700" />
      </div>

      <h1 className="text-2xl font-bold text-gray-900">
        You're currently offline
      </h1>

      <p className="mt-3 max-w-md text-gray-600">
        SmartHotel cannot connect to the server right now.
        Please check your internet connection and try again.
      </p>

      <p className="mt-2 text-sm text-gray-500">
        Reservations, payments and other live hotel operations
        require an active connection.
      </p>

      <Button className="mt-6" onClick={retryConnection}>
        Try Again
      </Button>

    </div>
  );
}

export default Offline;
