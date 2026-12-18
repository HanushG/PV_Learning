// int attendence =30;
// if(attendence>=75){
//     Console.WriteLine("Eligible for exam");
// }
// else{
//     Console.WriteLine("Attendence shortage");
// }

// // Ternary Operator

// string status = (attendence >=75)? "Pass": "Detained";
// Console.WriteLine("You are " + status);

// //String Interpolation
// var name ="Hanush";
// Console.WriteLine($"Hello {name}");

// //Loops- For
// for(int i = 1; i <= 3; i++)
// {
//     Console.WriteLine($"Attempt {i}");
// }
 
// //while
// var battery=10;
// while (battery < 0)
// {
//     Console.WriteLine($"Your battery percentage is {battery}");
//     battery--;
// }


// //For each
// string[] squads={"Quantum Compilers","Stark Stacks", "Binary Marvels", "Vibranium Core"};
// foreach (var squad in squads)
// {
//     Console.WriteLine(squad);
// }

// //Console I/O

// Console.Write("Enter your name:- ");
// string? Name= Console.ReadLine();   //? means it accepts null values also

// Console.Write("Enter your birth year:- ");
// int.TryParse(Console.ReadLine(), out int birthYear);

// Console.WriteLine($"Hi {Name}, you are rougly {2026-birthYear} years old");


var attempt =3;
start:
 Console.WriteLine("Enter your name: ");
 string? NAME=Console.ReadLine();
if (string.IsNullOrEmpty(NAME))
{
    attempt--;
    if (attempt == 0)
    {
        goto attemptCompleted;
    }
    else
    {
        Console.WriteLine($"Invalid Name.Your have {attempt} attempt remaining.");
    }
    goto start;
}
year:
Console.Write("Enter your birth year(YYYY): ");
int.TryParse(Console.ReadLine(), out int birthyear);
if(birthyear<0 ||birthyear > DateTime.Now.Year)
{
    attempt--;
    if (attempt == 0)
    {
        goto attemptCompleted;
    }
    else
    {
        Console.WriteLine($"Invalid Year. you have {attempt} attempt remaining.");
    }
    goto year;
}

Console.WriteLine($"Hey {NAME}, you are rougly {DateTime.Now.Year- birthyear} years old.");

attemptCompleted:
Console.WriteLine($"You're all attempts are over. Please try again later, Thank You.");

