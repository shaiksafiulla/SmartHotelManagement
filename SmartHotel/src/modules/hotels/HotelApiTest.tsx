import { useEffect, useState } from "react";
import { getHotels } from "@/services/hotelService";
import type { Hotel } from "@/types/hotel";

function HotelApiTest() {
  const [hotels, setHotels] = useState<Hotel[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    async function loadHotels() {
      try {
        const data = await getHotels();
        setHotels(data);
      } catch (err) {
        setError(
          err instanceof Error ? err.message : "Something went wrong."
        );
      } finally {
        setIsLoading(false);
      }
    }

    loadHotels();
  }, []);

  if (isLoading) {
    return <p>Loading hotels...</p>;
  }

  if (error) {
    return <p>Error: {error}</p>;
  }

  return (
    <div className="p-6">
      <h1 className="mb-4 text-2xl font-bold">Hotels from Backend</h1>

      <div className="space-y-3">
        {hotels.map((hotel) => (
          <div key={hotel.id} className="rounded-lg border p-4">
            <h2 className="font-semibold">{hotel.name}</h2>
            <p>Location: {hotel.location}</p>
            <p>Rating: {hotel.rating}</p>
          </div>
        ))}
      </div>
    </div>
  );
}

export default HotelApiTest;