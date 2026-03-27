<Query Kind="FSharpProgram" />

//1. The actual prime number calculations
let isDivisible a b = a % b = 0

let totalDiv x = [1..x] |> Seq.filter(fun y->isDivisible x y)

let isPrime x = totalDiv x |> Seq.length = 2

//2. Utility functions, really just to show what its doing
let print x = printfn "%s" x
let string x = x.ToString()

let concat x = String.concat "\r\n" x

//3. This is the statement that joins the functions together
[2..100_000]
	|> Seq.map(fun x->x, isPrime x)
	|> Seq.map(fun x-> string x)
	|> concat
	|> print