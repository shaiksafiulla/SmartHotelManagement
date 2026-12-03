
import {
  Bell,
  ChevronDown,
  Building2,
  UserCircle,
  Menu,
} from "lucide-react";
import { useNavigate } from "react-router";
import { logout } from "@/services/authService";
import { useState } from "react";

interface AppHeaderProps {
  onMenuClick: () => void;
}

function AppHeader({ onMenuClick }: AppHeaderProps) {
  const navigate = useNavigate();
  const [isProfileOpen, setIsProfileOpen] = useState(false);

  function handleLogout() {
    logout();
    navigate("/login", { replace: true });
  }
  return (
    <header className="flex h-16 items-center justify-between border-b bg-white px-4 md:px-6">

      {/* Mobile Menu + Organization and Property */}
      <div className="flex min-w-0 items-center gap-3 md:gap-6">

        <button
          onClick={onMenuClick}
          className="rounded-md p-2 hover:bg-gray-100 md:hidden"
          aria-label="Open navigation"
        >
          <Menu size={22} />
        </button>

        {/* Organization */}
        <div className="hidden sm:block">
          <p className="text-xs text-muted-foreground">Organization</p>
          <button className="flex items-center gap-2 text-sm font-medium">
            Grand Hospitality Group
            <ChevronDown size={16} />
          </button>
        </div>

        <div className="hidden h-8 border-l sm:block" />

        {/* Current Property */}
        <div className="min-w-0">
          <p className="text-xs text-muted-foreground">Current Property</p>
          <button className="flex max-w-full items-center gap-1 text-sm font-medium">
            <Building2 size={16} className="shrink-0" />
            <span className="truncate">Grand Palace - Bengaluru</span>
            <ChevronDown size={16} className="shrink-0" />
          </button>
        </div>

      </div>

      {/* User Actions */}
      {/* User Actions */}
      <div className="flex shrink-0 items-center gap-3 md:gap-5">

        <button
          className="relative text-gray-600 hover:text-gray-900"
          aria-label="Notifications"
        >
          <Bell size={20} />
          <span className="absolute -right-1 -top-1 h-2 w-2 rounded-full bg-red-500" />
        </button>

        {/* User Profile Dropdown */}
        <div className="relative">

          <button
            onClick={() => setIsProfileOpen(!isProfileOpen)}
            className="flex items-center gap-2 rounded-md p-2 hover:bg-gray-100"
          >
            <UserCircle size={30} className="text-gray-500" />

            <div className="hidden text-left sm:block">
              <p className="text-sm font-medium">Admin User</p>
              <p className="text-xs text-muted-foreground">
                Organization Admin
              </p>
            </div>

            <ChevronDown size={16} />
          </button>

          {isProfileOpen && (
            <div className="absolute right-0 z-50 mt-2 w-48 rounded-md border bg-white py-1 shadow-lg">

              <button
                onClick={handleLogout}
                className="w-full px-4 py-2 text-left text-sm text-red-600 hover:bg-gray-100"
              >
                Sign Out
              </button>

            </div>
          )}

        </div>

      </div>
    </header>
  );
}

export default AppHeader;
