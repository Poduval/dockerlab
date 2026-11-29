#* Health check
#* @serializer unboxedJSON
#* @get /health
function() {
  list(status = "ok")
}
