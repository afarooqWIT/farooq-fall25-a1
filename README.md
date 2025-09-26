# Take-home Assignment 1

## Introduction

This assignment is designed to get started on F# Development

## Grading

There are printf-based tests (proper "Junit"-like tests will be used later in the semester). Make
sure you pass all the unit tests *completely*. Partially passing a test will not be enough.

In addition to correctness, I will be grading the following items:

- Documentation: Every function should have the correct style of documentation (see below for
  details).
- Code Formatting: The code should be "neat" with proper indentation
- Warnings: The code should be free of any compiler warnings.

### Documentation

Every function should have a corresponding XML documentation. Here is an example:

    /// <summary>Returns the absolute value of a number</summary>
    /// <param name="x">The number</param>
    /// <returns>The absolute value </returns>
    let abs x =
        if (x >= 0) then x
        else (-x)

## Implementation

### numbers.fsx

In this file, you will write simple F# functions that categorize numbers.

- `isPositive` takes an integer and returns true if the integer is a positive number, false
  otherwise.
- `isNonZero` takes an integer and returns true if the integer is **not** zero, false if it is.
- `bothNonZero`, takes in two integers and returns true if both are not zero, false if at least one
  is zero.

To run, start a terminal and run the following command:

    dotnet fsi numbers.fsx

At the beginning, you'll get something like this:

    (isPositive 0) returned false
    (isPositive 3) returned false
    (isPositive -7) returned false
    (isPositive 11) returned false
    (isPositive -9) returned false
    (isNonZero 0) returned false
    (isNonZero 3) returned false
    ...


### feelsLike.fsx

The function `feelsLike` categorizes Farenheit temperatures into 4 categories and returns a string
for each category:

- Less than 20F, return "Cold"
- 20F--50F, return "Mild"
- 50F--80F, return "Warm"
- More than 80F, return "Hot"

To run, use the following command:

    dotnet fsi feelsLike.fsx

Some test cases:

| temperature | return |
| ----------- | ------ |
|     19      | "Cold" |
|     20      | "Mild" |
|     49      | "Mild" |
|     50      | "Warm" |

### numTotal.fsx

*NOTE: This is taken from the Canadian Computing Competition 2022, Junior.* [[1]](#ref1).

A regular-sized box contains 8 cupcakes, while a small-sized box contains 3 cupcakes.

Cmplete the function `numTotal`, that takes in two parameters: `r`, which contains the number
regular-sized boxes, and `s`, which is the number of small-sized boxes. It should return the total
number of cupcakes.

If either `r` or `s` is negative, just return 0.

To run, use the following command:

    dotnet fsi numTotal.fsx

Some test cases:

| regular | small | return |
| ------- | ----- | ------ |
|     1   |    1  |     11 |
|     3   |    0  |     24 |
|     3   |    -7  |     0 |

### pokemon.fsx

*NOTE: This is adapted from Dr. Anne Anderson Coding Contest 1* [[2]](#ref2).

Video Game Club has begun a Pokemon Nuzlocke, and they're stuck on a particularly hard Pokemon of
type E (for "enemy"). Because of this, the club has come to you for help.

Luckily for you, they're playing a simplified modded version of the game! In their mod, Pokemon can
has a move with two attributes: an integer base damage X and a type T . Their mod also only has
Fire, Water, and Grass type moves and Pokemon.

In their mod, Fire type moves deal double their base damage to Grass type Pokemon, half their base
damage rounded down to Water type Pokemon, and exactly their base damage (neutral) to Fire type
Pokemon. Similarly, Water type moves deal double their base damage to Fire type Pokemon, half
rounded down to Grass type Pokemon, and neutral (exactly the base damage) to other Water type
Pokemon. Grass type moves deal double damage to Water types, half rounded down to Fire types, and
neutral (exactly the base damage) to other Grass types.

Can you determine the maximum damage they can deal to the enemy Pokemon with a single move?

For invalid situations, just return 0.

To run, use the following command:

    dotnet fsi pokemon.fsx

### gamesBehind.fsx

In baseball and some sports, teams can have a statistic called "Games Behind (GB)" that shows the
gap between a leading team and a another team [[3]](#ref3). Given:

- WinLeading: Number of wins by leading team
- LossLeading: Number of losses by leading team
- WinX: Number of wins by team X
- LossX: Number of losses by team X

The Games Behind of team X is calculated by:

```math
GamesBehind =  {((Win_{Leading} - Loss_{Leading}) - (Win_X - Loss_X)) \over 2}
```

Cmplete the function `gamesBehind`, that takes in two tuples: `leading` which contains the standings
of the winning team, and `x`, of team X. Each tuple contains the team name, the number of wins, and
the number of losses. For example, `"Red Sox", 15, 10` means the red sox had 15 wins and 10 losses.

To run, use the following command:

    dotnet fsi gamesBehind.fsx

## References

- <a id="ref1">[1]</a> https://dmoj.ca/problem/ccc22j1
- <a id="ref2">[2]</a> https://dmoj.ca/problem/daacc1p2
- <a id="ref3">[3]</a> https://en.wikipedia.org/wiki/Games_behind

