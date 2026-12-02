
import { BrowserRouter, Routes, Route } from "react-router";

import ErpLayout from "./layouts/ErpLayout";

import Dashboard from "./pages/Dashboard";
import Rooms from "./pages/Rooms";
import Booking from "./pages/Booking";
import BookingDetails from "./pages/BookingDetails";
import NotFound from "./pages/NotFound";
import Offline from "./pages/Offline";
import GuestPage from "./modules/guests/GuestPage";

function App() {
  return (
    <BrowserRouter>
      <Routes>
        {/* Standalone pages */}
        <Route path="/offline" element={<Offline />} />

        {/* Main ERP application */}
        <Route element={<ErpLayout />}>
          <Route path="/dashboard" element={<Dashboard />} />
          <Route path="/rooms" element={<Rooms />} />
          <Route path="/booking" element={<Booking />} />
          <Route path="/bookings/:bookingId" element={<BookingDetails />} />

          <Route path="/guests" element={<GuestPage />} />

          <Route path="*" element={<NotFound />} />
        </Route>
      </Routes>
    </BrowserRouter>
  );
}

export default App;
