using System;
//question 1
public struct deliveryaddress
{
    public string city;
    public string street;
    public int builgingnumber;
    public deliveryaddress(string city, string street, int builgingnumber)

    {
       this. city = city;
       this. street = street;
       this. builgingnumber = builgingnumber;
    }
    public string getfulladdres()
    {
        return $"{builgingnumber},{street},{city}";
    }
}
//question 2
public struct shipment
{
    private string _trackingcode;
    private string _description;
    private double _weight;
    private decimal _deliveryfee;
    private deliveryaddress _destination;
    // trackingcode;
    public string trackingcode
    {
        get { return _trackingcode; }
    }
    //description
    public String description
    {
        get { return _description; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                _description = value;
        }
    }


    //weight

    public double weight
    {

        get { return _weight; }
        set
        {

            if (value > 0)
                _weight = value;
        }
    }
    //deliveryfee
    public decimal deliveryfee
    {
        get { return _deliveryfee; }
        private set
        {
            if (value > 0)
                _deliveryfee = value;
        }
    }
    //destination
    public deliveryaddress destination
    {
        get { return destination; }
        set { destination = value; }
    }
}

namespace assignment_06
{
    internal class Program
    {
        static void Main(string[] args)
        {
           
        }
    }
}
