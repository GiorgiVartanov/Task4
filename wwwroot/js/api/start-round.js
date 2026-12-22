import { API_HANDLER_URLS } from "../constants/api-constants.js"
import { postJson } from "./post-json.js"

export const startRound = (moveTitles) => postJson(API_HANDLER_URLS.startRound, { moveTitles })