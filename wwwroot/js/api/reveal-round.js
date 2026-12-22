import { API_HANDLER_URLS } from "../constants/api-constants.js"
import { postJson } from "./post-json.js"

export const revealRound = (roundId, playerMoveIndex) =>
  postJson(API_HANDLER_URLS.revealRound, { roundId, playerMoveIndex })