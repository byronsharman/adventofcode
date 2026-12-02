#{
  let waypoints = (114, 111, 121, 103, 98, 118)
  repr(
    // they gotta add a pipe operator!
    array(bytes(read("input.txt").trim()))
      .fold((pos: 0, dist: 0), ((pos, dist), wp) => {
        let loc = waypoints.position(x => wp == x)
        dist += loc - pos
        if loc <= pos {
          dist += 6
        }
        pos = calc.rem(dist, waypoints.len())

        (pos: pos, dist: dist)
      })
      .at("dist")
  )
}
