// ========== EMPLOYEE DATA ==========
string employeeName = "Mona Adel";
decimal basicSalary = 8000m;
decimal grossSales = 210000m;
decimal returnedSales = 6000m;
decimal monthlyTarget = 120000m;

// ========== VALIDATION ==========
bool isValid = true;
string errorMessage = "";

if(basicSalary < 0)
{
    isValid = false;
    errorMessage += "Error: Basic Salary cannot be negative.\n";
}
if(grossSales < 0)
{
    isValid = false;
    errorMessage += "Error: Gross sales cannot be negative.\n";
}
if(returnedSales < 0)
{
    isValid = false;
    errorMessage += "Error: Returned products value cannot be negative.\n";
}
if(returnedSales > grossSales)
{
    isValid = false;
    errorMessage += "Error: Returned products value cannot exceed gross sales.\n";
}
if(monthlyTarget <= 0)
{
    isValid = false;
    errorMessage += "Error: Monthly target must be greater than zero.\n";
}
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
    Console.WriteLine(errorMessage);
}
