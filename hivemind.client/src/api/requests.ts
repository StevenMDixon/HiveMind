import type { Tag } from "@/features/tags/types";
import type { Media } from "@/features/media/types";

const tagUrl = '/api/tags';

export const getTags = async (): Promise<Tag[]> => {
    const response = await fetch(tagUrl);

    if (response.ok) {
        const data = await response.json();
        return data.tags;
    }

    throw new Error(`Failed to fetch tags: ${response.status} ${response.statusText}`);
}


export const getRandomMediabyType = async (type?: string, library?: string | null): Promise<Media> => {
    let url = '/api/mediaitems/type'

    if(type) {
        url += '?type=' + type;
    }

    if(library) {
        url += (type ? '&' : '?') + 'library=' + library;
    }

    const response = await fetch(url, {
        method: 'GET',
        headers: { 'Content-Type': 'application/json' },
        body: null
    });

    if (!response.ok) {
        throw new Error(`Failed to fetch media: ${response.status} ${response.statusText}`);
    }

    const data = await response.json();
    console.log(data)
    return data;
};