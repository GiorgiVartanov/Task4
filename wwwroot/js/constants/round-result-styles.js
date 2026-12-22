import { ROUND_OUTCOME } from "./game-constants.js"

export const ROUND_RESULT_BASE_CLASSES = "text-center text-3xl font-extrabold min-h-12 mb-6"
export const ROUND_RESULT_STYLES = Object.freeze({
  [ROUND_OUTCOME.WIN]: { message: "You win!", colorClass: "text-success" },
  [ROUND_OUTCOME.LOSE]: { message: "You lose!", colorClass: "text-error" },
  [ROUND_OUTCOME.DRAW]: { message: "Draw!", colorClass: "text-warning" },
})