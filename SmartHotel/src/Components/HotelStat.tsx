type HotelStatProps = {
  title: string;
  value: number;
};

function HotelStat(props: HotelStatProps) {
  return (
    <div>
      <h3>{props.title}</h3>
      <p>{props.value}</p>
    </div>
  );
}

export default HotelStat;