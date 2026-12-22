import { DEFAULT_MOVE_TITLES } from "../constants/game-constants.js"

export const gameState = {
  moveTitles: [...DEFAULT_MOVE_TITLES],
  playerScore: 0,
  computerScore: 0,
  recentRounds: [],
  currentRound: null,
}
