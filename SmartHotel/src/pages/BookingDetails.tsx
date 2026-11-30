import { useParams } from "react-router";

function BookingDetails() {
  const { bookingId } = useParams();

  return (
    <div>
      <h1>Booking Details</h1>

      <p>Booking ID: {bookingId}</p>
    </div>
  );
}

export default BookingDetails;