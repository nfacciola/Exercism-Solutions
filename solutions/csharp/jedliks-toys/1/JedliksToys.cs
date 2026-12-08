class RemoteControlCar
{
    public int meters = 0;
    public int battery = 100;
    
    public static RemoteControlCar Buy()
    {
        return new RemoteControlCar();
    }

    public string DistanceDisplay()
    {
        return $"Driven {this.meters} meters";
    }

    public string BatteryDisplay()
    {
        if (this.battery <= 0){
            return "Battery empty";
        }
        return $"Battery at {this.battery}%";
    }

    public void Drive()
    {
        if(this.battery > 0){
            this.battery -= 1;
            this.meters += 20;
        }
    }
}
