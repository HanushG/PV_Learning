int attendence =30;
if(attendence>=75){
    Console.WriteLine("Eligible for exam");
}
else{
    Console.WriteLine("Attendence shortage");
}

// Ternary Operator

string status = (attendence >=75)? "Pass": "Detained";
Console.WriteLine("You are " + status);

//String Interpolation
var name ="Hanush";
Console.WriteLine($"Hello {name}");

//Loops- For
for(int i = 1; i <= 3; i++)
{
    Console.WriteLine($"Attempt {i}");
}
 
//while
var battery=-10;
while (battery < 0)
{
    Console.WriteLine($"Your battery percentage is {battery}");
    battery--;
}