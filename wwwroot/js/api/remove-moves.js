import { API_HANDLER_URLS } from "../constants/api-constants.js"
import { postJson } from "./post-json.js"

export const removeMoves = (moveTitles, moveIndex) =>
  postJson(API_HANDLER_URLS.removeMoves, { moveTitles, moveIndex })