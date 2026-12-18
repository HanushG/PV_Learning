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