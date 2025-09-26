/// TODO: Complete and document
let gamesBehind leader x =
    -1.0

// Tests. DO NOT CHANGE
printfn "(gamesBehind (A, 10,3) (B, 9, 4)) returned %.1f" (gamesBehind ("A", 10, 3) ("B", 9, 4))
printfn "(gamesBehind (A, 10,3) (C, 9, 4)) returned %.1f" (gamesBehind ("A", 10, 3) ("C", 6, 7))
printfn "(gamesBehind (A, 10,3) (D, 9, 4)) returned %.1f" (gamesBehind ("A", 10, 3) ("D", 4, 9))
printfn "(gamesBehind (A, 10,3) (E, 9, 4)) returned %.1f" (gamesBehind ("A", 10, 3) ("E", 3, 10))

// Test cases for the following season:
//   | Team    | Wins | Losses |
//   | ------- | ---- | ------ |
//   | Red Sox |  92  |   50   |
//   | Yankees |  85  |   57   |
//   | Twins   |  80  |   62   |
//   | Astros  |  75  |   67   |
//   | Rangers |  70  |   72   |
let redSox = "Red Sox", 92, 50
let yankees = "Yankees", 85, 57
let twins = "Twins", 80, 62
let astros = "Astros", 75, 67
let rangers = "Rangers", 70, 72

printfn "Yankees GB is %.1f" (gamesBehind redSox yankees)
printfn "Twins GB is %.1f" (gamesBehind redSox twins)
printfn "Astros GB is %.1f" (gamesBehind redSox astros)
printfn "Rangers GB is %.1f" (gamesBehind redSox rangers)
