class RemoteControlCar
{
    int speed;
    int batteryDrain;
    public int metersDriven;
    public int batteryPercentage;

    public RemoteControlCar(int _speed, int _batteryDrain)
    {
        this.speed = _speed;
        this.batteryDrain = _batteryDrain;
        this.metersDriven = 0;
        this.batteryPercentage = 100;
    }

    public bool BatteryDrained()
    {
        return this.batteryPercentage < this.batteryDrain;
    }

    public int DistanceDriven()
    {
        return this.metersDriven;
    }

    public void Drive()
    {
        if(this.batteryPercentage >= this.batteryDrain)
        {
            this.batteryPercentage -= this.batteryDrain;
            this.metersDriven += this.speed;
        }
    }

    public static RemoteControlCar Nitro()
    {
        return new RemoteControlCar(50, 4);
    }
}

class RaceTrack
{
    int distance;

    public RaceTrack(int _distance)
    {
        this.distance = _distance;
    }

    public bool TryFinishTrack(RemoteControlCar car)
    {
        while(car.batteryPercentage > 0)
        {
            car.Drive();
        }
        return car.metersDriven >= this.distance;
    }
}
