Console.WriteLine("please enter your invoice amount : ");
double invoice = double.Parse(Console.ReadLine());

Console.WriteLine("please enter your customer type : Gold , Silver , Regular : ");
string customerType =  Console.ReadLine();

double discound = 0;

if (invoice <= 100) 
{
    if  (customerType == "Gold" || customerType == "gold")
    {
        discound =  (invoice * 0.20);
        invoice -= (invoice * 0.20);
    }
    else if (customerType == "Silver" || customerType == "silver")
    {
        discound = (invoice * 0.10);
        invoice -= (invoice * 0.10);
    }
    else if (customerType == "Regular" || customerType == "regular")
    {
        discound = (invoice * 0.05);
        invoice -= (invoice * 0.05);
    }
    else 
    {
        Console.WriteLine("Unknown customer type");
    };
}

if (invoice > 100) 
{
    if (customerType == "Gold" || customerType == "gold")
    {
        discound = (invoice * 0.25);
        invoice -= (invoice * 0.25);
    }
    else if (customerType == "Silver" || customerType == "silver")
    {
        discound = (invoice * 0.13);
        invoice -= (invoice * 0.13);
    }
    else if (customerType == "Regular" || customerType == "regular")
    {
        discound = (invoice * 0.07);
        invoice -= (invoice * 0.07);
    }
    else
    {
        Console.WriteLine("Unknown customer type");
    };
}
Console.WriteLine($"the final invoice = {invoice} JD");

Console.WriteLine($"the totle discound is = {discound} JD");