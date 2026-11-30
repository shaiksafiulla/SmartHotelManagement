import { Link, Outlet } from "react-router";

function MainLayout() {
  return (
    <div>
      <nav>
        <Link to="/dashboard">Dashboard</Link>
        {" | "}
        <Link to="/rooms">Rooms</Link>
        {" | "}
        <Link to="/booking">Booking</Link>
        {" | "}
        <Link to="/bookings/101">Booking Details</Link>
      </nav>

      <hr />

      <Outlet />
    </div>
  );
}

export default MainLayout;