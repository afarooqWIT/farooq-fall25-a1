/// TODO: Complete and document this
let isPositive x =
    false

/// TODO: Complete and document this
let isNonZero x =
    false

/// TODO: Complete and document this
let bothNonZero x y =
    false

// Tests. DO NOT CHANGE
printfn "(isPositive 0) returned %b" (isPositive 0)
printfn "(isPositive 3) returned %b" (isPositive 3)
printfn "(isPositive -7) returned %b" (isPositive -7)
printfn "(isPositive 11) returned %b" (isPositive 11)
printfn "(isPositive -9) returned %b" (isPositive -9)

printfn "(isNonZero 0) returned %b" (isNonZero 0)
printfn "(isNonZero 3) returned %b" (isNonZero 3)
printfn "(isNonZero -7) returned %b" (isNonZero -7)
printfn "(isNonZero 11) returned %b" (isNonZero 11)
printfn "(isNonZero -9) returned %b" (isNonZero -9)

printfn "(bothNonZero 0 0) returned %b" (bothNonZero 0 0)
printfn "(bothNonZero 3 -7) returned %b" (bothNonZero 3 -7)
printfn "(bothNonZero 0 -7) returned %b" (bothNonZero 0 -7)
printfn "(bothNonZero 3 0) returned %b" (bothNonZero 3 0)
printfn "(bothNonZero 11 -7) returned %b" (bothNonZero 11 -7)
printfn "(bothNonZero 0 -9) returned %b" (bothNonZero 0 -9)
printfn "(bothNonZero 11 0) returned %b" (bothNonZero 11 0)
