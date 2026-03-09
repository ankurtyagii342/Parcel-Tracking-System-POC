import http from 'k6/http'

export let options = {

    vus: 1000,
    duration: '2m'
}

export default function () {

    let payload = JSON.stringify({

        trackingId: "TRK"+Math.random(),

        status: "SOURCE_SORT",

        eventTimeUtc: new Date().toISOString(),

        locationId: "HUB1",

        actorId: "SCANNER"
    })

    http.post(
        'http://localhost:7071/api/scan',
        payload,
        { headers: { 'Content-Type': 'application/json' } }
    )
}