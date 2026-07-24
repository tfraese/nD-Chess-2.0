A chess client (and eventually full blown engine) build in Unity3D being designed to handle extremely non-standard and higher dimensional boards ranging from hypercuboids, topological manifolds like toroids and klein bottles, hypertoroids, hexagonal boards, multiplayer boards, etc.

Additionally, the design goal is for any board developed to (in theory, performance issues aside) support multiverse-time travel as well.

A piece editor will exist for players to design their own pieces in a format that naturally extends to any arbitrary number of dimensions or players.
A board editor will exist for players to construct their own sized and (limited) shaped boards
A layout editor will exist for players to construct their own starting layouts
A multiverse editor will exist for players to construct turn zero or multi-timeline game variants
And a history editor will exist for players to construct their own puzzles

Further design goals include a lobby system and program flow that allows for players to "hot seat" in which if a player leaves, the opposing player can accept it as a forfeit, or open up the game to any current spectators in the room, a robust save system to save and load games as they happen, as well as periodic recovery saves, material and visual customization, transposition options to view boards from different perspectives (including 2D), analysis tools that highlight monagonals, diagonals, triagonals, quadragonals... and so one from any given square on the board for both lines and all reachable squares. Additionally the ability to see all squares any given set of pieces is threatening, or all squares a piece can move to that are threatened, all toggleable from the game instance settings to control what features are and aren't allowed so games can range from heavily computer assisted to not even having a visualizer, depending on personal preferance.

Currently using Unity version 6.5 (6000.5.4f1) with UI Toolkit (included) and so far no dependencies.

Network solution has not been decided on or built yet, nor has  UI.

To get started with development, clone the project into an empty 3D Unity 6 project (Universal Rendering Pipeline)
