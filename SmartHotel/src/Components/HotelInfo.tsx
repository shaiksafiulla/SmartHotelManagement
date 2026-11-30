import HotelStat from "./HotelStat";
import { HotelHeader, HotelFooter } from "./HotelComponent";

function HotelInfo() {
  return (
    <div>
    <HotelHeader></HotelHeader>        
     <HotelStat title="Available Rooms Count" value={25} /> 
     <HotelFooter></HotelFooter>
    </div>
  );
}

export default HotelInfo;