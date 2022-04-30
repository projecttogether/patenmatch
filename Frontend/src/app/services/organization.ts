import { GeoPosition } from './geo-position';

export interface Organization {
  id: string;
  name: string;
  email: string;
  location: GeoPosition;
  capacity: number;
  provided_purposes: number[];
}
