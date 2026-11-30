import { useNavigate } from "react-router";

function Booking() {
  const navigate = useNavigate();

  function handleBooking() {
    console.log("Booking created successfully");

    navigate("/dashboard");
  }

  return (
    <div>
      <h1>Create Booking</h1>

      <button onClick={handleBooking}>
        Confirm Booking
      </button>
    </div>
  );
}

export default Booking;