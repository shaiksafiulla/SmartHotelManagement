
import { Button } from "@/components/ui/button";

function Dashboard() {
  return (
    <div className="space-y-4 p-6">
      <div>
       <h1 className="text-2xl font-bold">SmartHotel Dashboard</h1>
        <p className="text-muted-foreground">
          Welcome to the Hotel Management System.
        </p>
      </div>

      <div className="flex flex-col gap-3 sm:flex-row sm:flex-wrap">
  <Button className="w-full sm:w-auto">
    New Reservation
  </Button>

  <Button variant="outline" className="w-full sm:w-auto">
    View Reservations
  </Button>

  <Button variant="destructive" className="w-full sm:w-auto">
    Cancel Reservation
  </Button>
</div>
    </div>
  );
}

export default Dashboard;
