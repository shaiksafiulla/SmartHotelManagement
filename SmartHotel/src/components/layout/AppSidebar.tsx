
import {
  LayoutDashboard,
  Building2,
  CalendarDays,
  Users,
  BedDouble,
  ClipboardList,
  CreditCard,
  Package,
  BarChart3,
  Settings,
  X,
} from "lucide-react";

import { Link } from "react-router";

interface AppSidebarProps {
  isOpen: boolean;
  onClose: () => void;
}

const navigationItems = [
  { label: "Dashboard", path: "/dashboard", icon: LayoutDashboard },
  { label: "Properties", path: "/properties", icon: Building2 },
  { label: "Reservations", path: "/reservations", icon: CalendarDays },
  { label: "Guests", path: "/guests", icon: Users },
  { label: "Rooms", path: "/rooms", icon: BedDouble },
  { label: "Housekeeping", path: "/housekeeping", icon: ClipboardList },
  { label: "Finance", path: "/finance", icon: CreditCard },
  { label: "Inventory", path: "/inventory", icon: Package },
  { label: "Reports", path: "/reports", icon: BarChart3 },
  { label: "Administration", path: "/administration", icon: Settings },
];

function AppSidebar({ isOpen, onClose }: AppSidebarProps) {
  return (
    <aside
      className={`
        fixed inset-y-0 left-0 z-40
        flex w-64 flex-col border-r bg-white p-4
        transition-transform duration-300
        md:static md:min-h-screen md:translate-x-0
        ${isOpen ? "translate-x-0" : "-translate-x-full"}
      `}
    >
      <div className="mb-8 flex items-center justify-between">
        <div>
          <h2 className="text-xl font-bold">SmartHotel</h2>
          <p className="text-sm text-muted-foreground">
            Management ERP
          </p>
        </div>

        <button
          onClick={onClose}
          className="rounded-md p-2 hover:bg-gray-100 md:hidden"
          aria-label="Close navigation"
        >
          <X size={20} />
        </button>
      </div>

      <nav className="space-y-1">
        {navigationItems.map((item) => {
          const Icon = item.icon;

          return (
            <Link
              key={item.path}
              to={item.path}
              onClick={onClose}
              className="flex items-center gap-3 rounded-lg px-3 py-2 text-sm text-gray-600 transition-colors hover:bg-gray-100 hover:text-gray-900"
            >
              <Icon size={18} />
              <span>{item.label}</span>
            </Link>
          );
        })}
      </nav>
    </aside>
  );
}

export default AppSidebar;
