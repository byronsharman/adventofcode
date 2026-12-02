#{
  read("input.txt")
    .split("\n")
    .slice(0, -1)
    .fold((:), (acc, num) => acc + ((num): acc.at(num, default: 0) + 1))
    .pairs()
    // .sorted(key: ((k, v)) => v, by: (a, b) => a > b) // Part 1
    .sorted(key: ((k, v)) => v) // Part 2
    .slice(0, 3)
    .map(((k, v)) => int(k))
    .product()
}
