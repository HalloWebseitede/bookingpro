FROM golang:1.24-alpine AS build
WORKDIR /src
COPY go.mod ./
COPY *.go ./
RUN CGO_ENABLED=0 go build -trimpath -o /out/bookingpro-print-agent .

FROM alpine:3.21
RUN apk add --no-cache ca-certificates tzdata \
    && adduser -D -H -u 10001 agent \
    && mkdir -p /var/lib/bookingpro-print-agent \
    && chown agent:agent /var/lib/bookingpro-print-agent
COPY --from=build /out/bookingpro-print-agent /usr/local/bin/bookingpro-print-agent
USER agent
ENTRYPOINT ["/usr/local/bin/bookingpro-print-agent"]
CMD ["/etc/bookingpro-print-agent/config.json"]
