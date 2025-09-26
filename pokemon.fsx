/// TODO: Complete and document this
let damage e x t =
    0

// Tests. DO NOT CHANGE
printfn "(damage \"FIRE\" 10 \"FIRE\")  returned %d" (damage "FIRE" 10 "FIRE")
printfn "(damage \"FIRE\" 10 \"WATER\") returned %d" (damage "FIRE" 10 "WATER")
printfn "(damage \"FIRE\" 10 \"GRASS\") returned %d" (damage "FIRE" 10 "GRASS")

printfn "(damage \"FIRE\" 15 \"FIRE\")  returned %d" (damage "FIRE" 15 "FIRE")
printfn "(damage \"FIRE\" 15 \"WATER\") returned %d" (damage "FIRE" 15 "WATER")
printfn "(damage \"FIRE\" 15 \"GRASS\") returned %d" (damage "FIRE" 15 "GRASS")

printfn ""

printfn "(damage \"GRASS\" 10 \"FIRE\")  returned %d" (damage "GRASS" 10 "FIRE")
printfn "(damage \"GRASS\" 10 \"WATER\") returned %d" (damage "GRASS" 10 "WATER")
printfn "(damage \"GRASS\" 10 \"GRASS\") returned %d" (damage "GRASS" 10 "GRASS")

printfn "(damage \"GRASS\" 15 \"FIRE\")  returned %d" (damage "GRASS" 15 "FIRE")
printfn "(damage \"GRASS\" 15 \"WATER\") returned %d" (damage "GRASS" 15 "WATER")
printfn "(damage \"GRASS\" 15 \"GRASS\") returned %d" (damage "GRASS" 15 "GRASS")

printfn ""

printfn "(damage \"WATER\" 10 \"FIRE\")  returned %d" (damage "WATER" 10 "FIRE")
printfn "(damage \"WATER\" 10 \"WATER\") returned %d" (damage "WATER" 10 "WATER")
printfn "(damage \"WATER\" 10 \"GRASS\") returned %d" (damage "WATER" 10 "GRASS")

printfn "(damage \"WATER\" 15 \"FIRE\")  returned %d" (damage "WATER" 15 "FIRE")
printfn "(damage \"WATER\" 15 \"WATER\") returned %d" (damage "WATER" 15 "WATER")
printfn "(damage \"WATER\" 15 \"GRASS\") returned %d" (damage "WATER" 15 "GRASS")
