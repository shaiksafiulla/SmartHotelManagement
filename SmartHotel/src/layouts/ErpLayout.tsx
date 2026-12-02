

import { Outlet } from "react-router";
import { useEffect, useState } from "react";

import AppSidebar from "@/components/layout/AppSidebar";
import AppHeader from "@/components/layout/AppHeader";
import NetworkStatus from "@/components/layout/NetworkStatus";
import ReloadPrompt from "@/components/layout/ReloadPrompt";
import { Toaster } from "sonner";



function ErpLayout() {
  const [isSidebarOpen, setIsSidebarOpen] = useState(false);

  useEffect(() => {
    function handleKeyDown(event: KeyboardEvent) {
      if (event.key === "Escape") {
        setIsSidebarOpen(false);
      }
    }

    window.addEventListener("keydown", handleKeyDown);

    return () => {
      window.removeEventListener("keydown", handleKeyDown);
    };
  }, []);

  return (
    <div className="flex min-h-screen bg-gray-50">

      {/* Mobile backdrop */}
      {isSidebarOpen && (
        <div
          className="fixed inset-0 z-30 bg-black/40 md:hidden"
          onClick={() => setIsSidebarOpen(false)}
          aria-hidden="true"
        />
      )}

      <AppSidebar
        isOpen={isSidebarOpen}
        onClose={() => setIsSidebarOpen(false)}
      />

      <div className="flex min-w-0 flex-1 flex-col">
        <AppHeader
          onMenuClick={() => setIsSidebarOpen(true)}
        />
        <NetworkStatus />

        <main className="flex-1 p-4 md:p-6">
          <Outlet />
        </main>
      </div>
      <ReloadPrompt />
      <Toaster position="top-right" richColors closeButton />
    </div>
  );
}

export default ErpLayout;
