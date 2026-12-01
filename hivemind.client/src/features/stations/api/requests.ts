import type PaginatedDataResponse from '../../../utilities/PaginatedData';
import type { Station } from '../types'; 

export const getStation = async (id: string): Promise<Station> => {
    const response = await fetch('/api/stations/' + id);
    
    if (!response.ok) {
        throw new Error(`Failed to fetch station: ${response.status} ${response.statusText}`);
    }

    const data = await response.json();

    return data.station;
};

export const getStations = async (): Promise<Station[]> => {
    const response = await fetch('/api/stations');

    if (!response.ok) {
        throw new Error(`Failed to fetch stations: ${response.status} ${response.statusText}`);
    }

    const data = await response.json();

    return data.stations;
};

export const updateStation = async(station: Station) => {
    const results = await fetch('/api/stations/' + station.id, {
        method: 'PUT',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ ...station }),
    });

    if (!results.ok) {
        throw new Error(`Failed to update station: ${results.status} ${results.statusText}`);
    }

    return results;
}

export const createStation = async (station: Station) => {
    const response = await fetch('/api/stations', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ ...station }),
    });

    if (!response.ok) {
        throw new Error(`Failed to create station: ${response.status} ${response.statusText}`);
    }

    return response;
}

export const deleteStation = async (stationId: number) => {
    const response = await fetch(`/api/stations/${stationId}`, {
        method: 'DELETE',
        headers: { 'Content-Type': 'application/json' }
    });
    
    if (!response.ok) {
        throw new Error(`Failed to delete station: ${response.status} ${response.statusText}`);
    }

    return response;
}


export const search = async (searchTerm: string, page: number, count: number): Promise<PaginatedDataResponse<Station>> => {
    let url = "/api/stations";

    url += `?search=${searchTerm}&count=${count}&page=${page}`;

    const response = await fetch(url);

    if (!response.ok) {
        throw new Error(`Failed to fetch stations: ${response.status} ${response.statusText}`);
    }

    const data = await response.json();
    return {data: data.stations, dataCount: data.dataCount} as PaginatedDataResponse<Station>;
};