// ========== EMPLOYEE DATA ==========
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

    // ========== REPORT ==========
    Console.WriteLine("Employee Name : " + employeeName);
    Console.WriteLine("Net Sales     : " + netSales);
}
else
{
    //   print errorMessage
}
