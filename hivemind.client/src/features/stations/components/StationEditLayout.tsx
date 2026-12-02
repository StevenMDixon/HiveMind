import { Container } from "@mui/material"
import type { Station } from '../types';

import CustomForm from '@/components/CustomForm';
import { fields } from '../fields';

import { useStationUpdateHook } from '../hooks/stationHooks';
import { useNavigate } from "react-router-dom";

interface StationEditLayoutProps {
    stationData: Station
}

const StationEditLayout = ({ stationData }: StationEditLayoutProps) => {

    const { mutateAsync: updateStation } = useStationUpdateHook();
    const navigate = useNavigate();

    const handleSaveStation = async (item: Station) => {
        try {
            await updateStation(item);
            navigate(-1);
        }
        catch (error) {
            console.error(error);
        }
    }

    return (
        <Container sx={{ mt: 5 }}>
            {
                stationData &&
                <CustomForm title={stationData.name} save={handleSaveStation} initialValue={stationData} fields={fields} />
            }
        </Container>
    )
}

export default StationEditLayout;