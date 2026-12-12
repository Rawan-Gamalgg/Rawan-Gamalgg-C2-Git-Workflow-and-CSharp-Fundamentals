// ========== EMPLOYEE DATA ==========
using System.Runtime.Intrinsics.X86;

string employeeName = "Mona Adel";
decimal basicSalary = 8000m;
decimal grossSales = 210000m;
decimal returnedSales = 6000m;
decimal monthlyTarget = 120000m;

// ========== VALIDATION ==========
bool isValid = true;
string errorMessage = "";

if (isValid)
{
    // ========== CALCULATIONS ==========
    decimal netSales = grossSales - returnedSales;
    //Achievement %  net sales ÷ monthly target  100. Always
    //use net sales, never gross.
    decimal achievementPercentage = (netSales / monthlyTarget) * 100;

    decimal commissionRate = 0m;
    if (achievementPercentage < 50)
    {
        commissionRate = 0;
    }
    else if(achievementPercentage >= 50 && achievementPercentage < 100)
    {
        commissionRate = 2;
    }
    else if (achievementPercentage >= 100 && achievementPercentage < 150)
    {
        commissionRate = 5;
    }
    else if (achievementPercentage >= 150)
    {
        commissionRate = 8;
    }
    
    decimal originalCommission = netSales * (commissionRate / 100);


    // ========== REPORT ==========
    Console.WriteLine("Employee Name : " + employeeName);
    Console.WriteLine("Net Sales     : " + netSales);
    Console.WriteLine("Achievement   : " + achievementPercentage);
    Console.WriteLine("Commission Rate   : " + commissionRate);
    Console.WriteLine("Original Commission : " + originalCommission);
}
else
{
    //   print errorMessage
}
