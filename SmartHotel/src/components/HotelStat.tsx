type HotelStatProps = {
  title: string;
  value: number;
};

function HotelStat({ title, value }: HotelStatProps) {
  return (
    <div>
      <h3>{title}</h3>
      <p>{value}</p>
    </div>
  );
}

export default HotelStat;